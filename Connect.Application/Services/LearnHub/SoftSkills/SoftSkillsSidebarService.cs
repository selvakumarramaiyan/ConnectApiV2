using Connect.Application.Common.Helpers;
using Connect.Application.Common.Models;
using Connect.Application.DTOs.Responses.LearnHub.SoftSkills;
using Connect.Application.Interfaces.Repositories.LearnHub.SoftSkills;
using Connect.Application.Interfaces.Services.LearnHub.SoftSkills;
using Microsoft.Extensions.Logging;
using System.Net;

namespace Connect.Application.Services.LearnHub.SoftSkills
{
    public sealed class SoftSkillsSidebarService : ISoftSkillsSidebarService
    {
        private readonly ISoftSkillsSidebarRepository _repository;
        private readonly ILogger<SoftSkillsSidebarService> _logger;

        public SoftSkillsSidebarService(ISoftSkillsSidebarRepository repository, ILogger<SoftSkillsSidebarService> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public async Task<ServiceResultInfo<List<SoftSkillsSidebarResponseDto>>> GetSidebarAsync(
                CancellationToken cancellationToken = default)
        {
            return await ServiceExecutionHelper.ExecuteServiceCallAsync<
                List<SoftSkillsSidebarResponseDto>>(
                dbCall: async ct =>
                {
                    var items = await _repository.GetSidebarAsync(ct);

                    var nodes = items.ToDictionary(
                        x => x.VId,
                        x => new SoftSkillsSidebarResponseDto
                        {
                            VId = x.VId,
                            Training = x.Training ?? string.Empty,
                            ProcessTraining = x.ProcessTraining,
                            ModuleId = x.ModuleId,
                            VideoId = x.VideoId,
                            VFlag = x.VFlag,
                            OrderId = x.OrderId,
                            ParentId = x.ParentId,
                            Active = x.Active,
                            NavigationPath = GetNavigationPath(
                                x.VId,
                                x.VFlag,
                                x.VideoId)
                        });

                    var roots = new List<SoftSkillsSidebarResponseDto>();

                    foreach (var item in items)
                    {
                        var node = nodes[item.VId];

                        if (!item.ParentId.HasValue)
                        {
                            roots.Add(node);
                        }
                        else if (nodes.TryGetValue(
                            item.ParentId.Value,
                            out var parent))
                        {
                            parent.Children.Add(node);
                        }
                        else
                        {
                            _logger.LogWarning(
                                "Sidebar node {VId} references missing ParentId {ParentId}.",
                                item.VId,
                                item.ParentId);
                        }
                    }

                    SortChildren(roots);

                    return roots;
                },

                resultHandler: data =>
                    ServiceResultInfo<List<SoftSkillsSidebarResponseDto>>
                        .SuccessResult(
                            "Sidebar menu retrieved successfully.",
                            data,
                            HttpStatusCode.OK),

                logger: _logger,
                operationName: nameof(GetSidebarAsync),
                logContext: new { Module = "SoftSkills" },
                cancellationToken: cancellationToken);
        }

        private static string? GetNavigationPath(
            int vId,
            int? vFlag,
            string? videoId)
        {
            if (vFlag == 1 &&
                !string.IsNullOrWhiteSpace(videoId))
            {
                return $"/learn-hub/soft-skills/video/{vId}";
            }

            return vId switch
            {
                2 => "/learn-hub/soft-skills/dashboard",

                3 => "/learn-hub/soft-skills/archives",

                8 => "/learn-hub/soft-skills/email-etiquette/8",

                16 => "/learn-hub/soft-skills/usa-introduction/16",

                _ => null
            };
        }

        private static void SortChildren(List<SoftSkillsSidebarResponseDto> nodes)
        {
            nodes.Sort((a, b) =>
            {
                int result = Nullable.Compare(
                    a.OrderId,
                    b.OrderId);

                return result != 0
                    ? result
                    : a.VId.CompareTo(b.VId);
            });

            foreach (var node in nodes)
            {
                SortChildren(node.Children);
            }
        }
    }
}
