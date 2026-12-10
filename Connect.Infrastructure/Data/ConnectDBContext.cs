using Connect.Domain.Entities;
using Connect.Domain.Entities.LearnHub;
using Microsoft.EntityFrameworkCore;

namespace Connect.Infrastructure.Data
{
    public class ConnectDBContext : DbContext
    {
        public ConnectDBContext(DbContextOptions<ConnectDBContext> options) : base(options){}

        //Connect
        public DbSet<USERS_MASTERS> Users { get; set; }
        public DbSet<ActivityMaster> Activities { get; set; }
        public DbSet<LoginHistory> LoginHistories { get; set; }
        public DbSet<MfaChallenge> MfaChallenges => Set<MfaChallenge>();
        public DbSet<Client> Clients => Set<Client>();
        public DbSet<ClientContact> ClientContacts => Set<ClientContact>();
        public DbSet<ReportingManagerMaster> ReportingManagers => Set<ReportingManagerMaster>();
        public DbSet<UserProcessAssignment> UserProcessAssignment => Set<UserProcessAssignment>();
        public DbSet<ClientCompiled> ClientCompiledRecords => Set<ClientCompiled>();
        public DbSet<ClientSow> ClientSows => Set<ClientSow>();
        public DbSet<ClientMsa> ClientMsas => Set<ClientMsa>();
        public DbSet<ClientOtherDoc> ClientOtherDocs => Set<ClientOtherDoc>();
        public DbSet<ProcessMaster> ProcessMasters => Set<ProcessMaster>();
        public DbSet<AccountLockout> AccountLockouts => Set<AccountLockout>();
        public DbSet<CAPAErrorMaster> CAPAErrorMaster => Set<CAPAErrorMaster>();
        public DbSet<RoleType> RoleTypes => Set<RoleType>();
        public DbSet<CAPALog> CAPALogs => Set<CAPALog>();
        public DbSet<MiscellaneousMaster> MiscellaneousMasters => Set<MiscellaneousMaster>();
        public DbSet<ClientSop> ClientSops => Set<ClientSop>();
        public DbSet<Agency> Agencies => Set<Agency>();
        public DbSet<Production> Productions => Set<Production>();
        public DbSet<ClientProcessManager> ClientProcessManagers => Set<ClientProcessManager>();
        public DbSet<UserClientAssign> UserClientAssigns => Set<UserClientAssign>();


        //learn hub
        public DbSet<TdsMenuListMaster> TdsMenuListsMaster => Set<TdsMenuListMaster>();
        public DbSet<TdsVideoPlaybackDig> TdsVideoPlaybacks => Set<TdsVideoPlaybackDig>();
        public DbSet<SoftSkillsArchive> SoftSkillsArchives => Set<SoftSkillsArchive>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<USERS_MASTERS>(entity =>
            {
                entity.ToTable("TBL_USERS_MASTERS", "Conn");
                entity.HasKey(e => e.User_ID);
            });
            modelBuilder.Entity<AccountLockout>(entity =>
            {
                entity.ToTable("Tbl_Account_Lockout_Dig", "Conn");
                entity.HasKey(e => e.LockoutId);
            });
            modelBuilder.Entity<ActivityMaster>(entity =>
            {
                entity.ToTable("TBL_Activity_Master", "Conn");
                entity.HasKey(x => x.Aid);
                entity.Property(x => x.Aid).HasColumnName("AId").ValueGeneratedOnAdd();
                entity.Property(x => x.ClientId).HasColumnName("CID");
                entity.Property(x => x.ProcessId).HasColumnName("PID");
                entity.Property(x => x.SubProcessId).HasColumnName("SPID");
                entity.Property(x => x.ActivityName).HasColumnType("varchar(max)");
                entity.Property(x => x.AddedDate).HasColumnType("date");
                entity.Property(x => x.UpdatedDate).HasColumnType("date");
                entity.Property(x => x.Frequency).HasMaxLength(500).IsUnicode(false);
                entity.Property(x => x.Description).HasColumnType("varchar(max)");
                entity.Property(x => x.EffDate).HasColumnName("Eff_Date").HasColumnType("datetime");
                entity.Property(x => x.SlaTat).HasColumnName("SLA_TAT").HasMaxLength(500).IsUnicode(false);
                entity.Property(x => x.SlaAccuracy).HasColumnName("SLA_Accuracy").HasPrecision(18, 0);
                entity.Property(x => x.StdTime).HasColumnName("Std_Time").HasMaxLength(50).IsUnicode(false);
                entity.Property(x => x.Fte).HasColumnName("FTE").HasMaxLength(500).IsUnicode(false);
                entity.Property(x => x.AuditBilling).HasColumnName("Audit_Billing");
                entity.Property(x => x.ClientSpocOne).HasColumnName("ClientSPOC_One").HasMaxLength(500).IsUnicode(false);
                entity.Property(x => x.ClientSpocTwo).HasColumnName("ClientSPOC_Two").HasMaxLength(500).IsUnicode(false);
                entity.Property(x => x.ClientSpocThree).HasColumnName("ClientSPOC_Three").HasMaxLength(500).IsUnicode(false);
                entity.Property(x => x.TermDate).HasColumnType("date");
            });
            modelBuilder.Entity<LoginHistory>(entity =>
            {
                entity.ToTable("Tbl_Login_History", "Conn");
                entity.HasKey(e => e.Lid);
                entity.Property(e => e.Lid).ValueGeneratedOnAdd();   // IDENTITY
                entity.Property(e => e.Username).HasMaxLength(50);
                entity.Property(e => e.IpAddress).HasMaxLength(50);
                entity.Property(e => e.Country).HasMaxLength(100);
                entity.Property(e => e.City).HasMaxLength(100);
                entity.Property(e => e.PostalCode).HasMaxLength(20);
                entity.Property(e => e.Network).HasMaxLength(40);
                entity.Property(e => e.Connectiontype).HasMaxLength(30);
                entity.Property(e => e.UserType).HasMaxLength(30);
                entity.Property(e => e.ISP).HasMaxLength(30);
                entity.Property(e => e.TimeZone).HasMaxLength(30);
            });
            modelBuilder.Entity<MfaChallenge>(e =>
             {
                 e.ToTable("Tbl_MfaChallenge_Dig", "Conn");
                 e.HasKey(x => x.MfaChallengeId);
                 e.Property(x => x.Channel).HasMaxLength(20).IsUnicode(false).IsRequired();
                 e.Property(x => x.Otp).HasMaxLength(6).IsUnicode(false).IsRequired(false);
                 e.Property(x => x.OtpHash).HasMaxLength(64).IsFixedLength().IsUnicode(false).IsRequired();
                 e.Property(x => x.Purpose).HasMaxLength(30).IsUnicode(false).IsRequired().HasDefaultValue("LOGIN");
                 e.HasIndex(x => new { x.UserId, x.Purpose, x.Active, x.IsUsed });   // replaces the old index
             });
            modelBuilder.Entity<ReportingManagerMaster>(entity =>
            {
                entity.ToTable("TBL_Reporting_Manager_Master", "Conn");
                entity.HasKey(e => e.UID);
                entity.Property(e => e.UserID).IsRequired();
                entity.Property(e => e.Reporting_manager).IsRequired();
                entity.Property(e => e.Active).IsRequired();
            });
            modelBuilder.Entity<UserProcessAssignment>(entity =>
            {
                entity.ToTable("TBL_USER_PROCESS_ASSIGN", "Conn");
                entity.HasKey(x => x.ID);
                entity.Property(x => x.ID).UseIdentityColumn();
                entity.Property(x => x.EmpID).HasMaxLength(50).IsUnicode(false).IsRequired();
                entity.Property(x => x.UserID).HasMaxLength(50).IsUnicode(false).IsRequired();
                entity.Property(x => x.ClientID).IsRequired();
                entity.Property(x => x.ClientName).HasMaxLength(200).IsUnicode(false).IsRequired();
                entity.Property(x => x.ProcessAssigned).HasColumnType("varchar(max)").IsUnicode(false).IsRequired();
                entity.Property(x => x.Active).HasDefaultValue(true);
                entity.Property(x => x.CreatedDate).HasColumnType("datetime");
                entity.Property(x => x.CreatedBy).HasMaxLength(50).IsUnicode(false);
                entity.Property(x => x.UpdatedDate).HasColumnType("datetime");
                entity.Property(x => x.UpdatedBy).HasMaxLength(50).IsUnicode(false);
            });
            modelBuilder.Entity<Client>(entity =>
            {
                entity.ToTable("TBL_CLIENT_DETAILS_LIST", "Conn");
                entity.HasKey(e => e.ClientId);
                entity.Property(e => e.ClientId).ValueGeneratedOnAdd();
                entity.Property(e => e.ClientName).HasColumnType("nvarchar(max)");
                entity.Property(e => e.Industry).HasMaxLength(500);
                entity.Property(e => e.Address).HasMaxLength(500);
                entity.Property(e => e.City).HasMaxLength(500);
                entity.Property(e => e.State).HasMaxLength(50);
                entity.Property(e => e.Zip).HasMaxLength(50);
                entity.Property(e => e.PhoneNo).HasMaxLength(50);
                entity.Property(e => e.Logos).HasMaxLength(500);
                entity.Property(e => e.Status).HasColumnType("int");
                entity.Property(e => e.StartDate).HasColumnType("datetime");
                entity.Property(e => e.EndDate).HasColumnType("datetime");
                entity.Property(e => e.Active).HasColumnType("int");
                entity.Property(e => e.Createdby).HasColumnType("int");
                entity.Property(e => e.Createddate).HasColumnType("datetime");
                entity.Property(e => e.Updatedby).HasColumnType("int");
                entity.Property(e => e.Updateddate).HasColumnType("datetime");
                entity.Property(e => e.ContactFirstName).HasColumnName("Contact_First_Name").HasColumnType("varchar(max)");
                entity.Property(e => e.ContactLastName).HasColumnName("Contact_Last_Name").HasColumnType("varchar(max)");
                entity.Property(e => e.ContactEmail).HasColumnName("Contact_Email").HasColumnType("varchar(max)");
                entity.Property(e => e.ContactPhone).HasColumnName("Contact_Phone").HasColumnType("varchar(max)");
                entity.Property(e => e.TypeOfClient).HasColumnType("varchar(max)");
                entity.Property(e => e.ContactUpdatedby).HasColumnName("Contact_Updatedby").HasColumnType("int");
                entity.Property(e => e.ContactUpdateddate).HasColumnName("Contact_Updateddate").HasColumnType("datetime");
            });
            modelBuilder.Entity<ClientContact>(entity =>
            {
                entity.ToTable("TBL_Client_Contact", "Conn");
                entity.HasKey(x => x.Ccid);
                entity.Property(x => x.Ccid).HasColumnName("CCID").ValueGeneratedOnAdd();
                entity.Property(x => x.ClientId).HasColumnName("ClientID");
                entity.Property(x => x.ContactName).HasMaxLength(500).IsRequired();
                entity.Property(x => x.Designation).HasMaxLength(400);
                entity.Property(x => x.Code).HasMaxLength(10).IsUnicode(false);
                entity.Property(x => x.ContactNumber).HasMaxLength(20);
                entity.Property(x => x.Extension).HasMaxLength(10).IsUnicode(false);
                entity.Property(x => x.EmailId).HasColumnName("EmailID").HasMaxLength(150);
                entity.Property(x => x.CreatedDate).HasColumnType("date");
                entity.Property(x => x.CreatedById).HasColumnName("CreatedByID");
                entity.Property(x => x.CreatedByName).HasMaxLength(500);
                entity.Property(x => x.UpdatedDate).HasColumnType("date");
                entity.Property(x => x.UpdatedById).HasColumnName("UpdatedByID");
                entity.Property(x => x.UpdatedByName).HasMaxLength(500);
            });
            modelBuilder.Entity<ClientCompiled>(entity =>
            {

                entity.ToTable("TBL_CLIENT_COMPILED", "Conn");
                entity.HasKey(x => x.CompiledId);
                entity.Property(x => x.CompiledId).HasColumnName("CompiledID").ValueGeneratedOnAdd();
                entity.Property(x => x.ClientId).HasColumnName("ClientID");
                entity.Property(x => x.Psid).HasColumnName("PSID");
                entity.Property(x => x.Process).HasColumnType("varchar(max)");
                entity.Property(x => x.SubProcess).HasColumnName("Sub_Process").HasColumnType("varchar(max)");
                entity.Property(x => x.ParentId).HasColumnName("ParentID");
                entity.Property(x => x.ProcessCreatedBy).HasColumnName("Process_Createdby");
                entity.Property(x => x.ProcessCreatedDate).HasColumnName("Process_Createddate").HasColumnType("datetime");
                entity.Property(x => x.ProcessUpdatedBy).HasColumnName("Process_Updatedby");
                entity.Property(x => x.ProcessUpdatedDate).HasColumnName("Process_updateddate").HasColumnType("datetime");
                entity.Property(x => x.SubprocessCreatedBy).HasColumnName("Subprocess_Createdby");
                entity.Property(x => x.SubprocessCreatedDate).HasColumnName("Subprocess_Createddate").HasColumnType("datetime");
                entity.Property(x => x.SubprocessUpdatedBy).HasColumnName("Subprocess_Updatedby");
                entity.Property(x => x.SubprocessUpdatedDate).HasColumnName("Subprocess_Updateddate").HasColumnType("datetime");
                entity.Property(x => x.StdTime).HasColumnName("Std_Time").HasColumnType("varchar(max)");
                entity.Property(x => x.EffDate).HasColumnName("Eff_Date").HasColumnType("datetime");
                entity.Property(x => x.TermDate).HasColumnName("TermDate").HasColumnType("datetime");
                entity.Property(x => x.Fte).HasColumnName("FTE").HasPrecision(18, 2);
                entity.Property(x => x.ContactName).HasMaxLength(500);
                entity.Property(x => x.Pa).HasColumnName("PA").HasMaxLength(50);
            });
            modelBuilder.Entity<ClientSow>(entity =>
            {
                entity.ToTable("TBL_SOW", "Conn");
                entity.HasKey(x => x.SowId);

                entity.Property(x => x.SowId).HasColumnName("SOWID").ValueGeneratedOnAdd();
                entity.Property(x => x.ClientId).HasColumnName("CID");
                entity.Property(x => x.ClientName).HasColumnName("Client").HasMaxLength(500);
                entity.Property(x => x.ProcessId).HasColumnName("PID");
                entity.Property(x => x.ProcessName).HasColumnName("Process").HasMaxLength(500);
                entity.Property(x => x.Fte).HasColumnName("FTE").HasMaxLength(100);
                entity.Property(x => x.Hrly).HasColumnName("HRLY").HasMaxLength(100);
                entity.Property(x => x.FlatFee).HasMaxLength(100);
                entity.Property(x => x.SowName).HasColumnName("SOW");
                entity.Property(x => x.CreatedDate).HasColumnType("date");
                entity.Property(x => x.CreatedById).HasColumnName("CreatedByID");
                entity.Property(x => x.CreatedByName).HasMaxLength(500);
                entity.Property(x => x.UpdatedDate).HasColumnType("date");
                entity.Property(x => x.UpdatedById).HasColumnName("UpdatedByID");
                entity.Property(x => x.UpdatedByName).HasMaxLength(500);
                entity.Property(x => x.TermDate).HasColumnType("date");
            });
            modelBuilder.Entity<ClientMsa>(entity =>
            {
                entity.ToTable("TBL_MSA", "Conn");
                entity.HasKey(x => x.MsaId);
                entity.Property(x => x.MsaId).HasColumnName("MSAID").ValueGeneratedOnAdd();
                entity.Property(x => x.ClientId).HasColumnName("CID");
                entity.Property(x => x.ClientName).HasColumnName("Client").HasMaxLength(500);
                entity.Property(x => x.MsaName).HasColumnName("MSA");
                entity.Property(x => x.MsaPath).HasColumnName("MSAPath");
                entity.Property(x => x.CreatedDate).HasColumnType("date");
                entity.Property(x => x.CreatedById).HasColumnName("CreatedByID");
                entity.Property(x => x.CreatedByName).HasMaxLength(500);
                entity.Property(x => x.UpdatedDate).HasColumnType("date");
                entity.Property(x => x.UpdatedById).HasColumnName("UpdatedByID");
                entity.Property(x => x.UpdatedByName).HasMaxLength(500);
                entity.Property(x => x.TermDate).HasColumnType("date");
            });
            modelBuilder.Entity<ClientOtherDoc>(entity =>
            {
                entity.ToTable("TBL_Connect_OtherDocs", "Conn");
                entity.HasKey(x => x.OdsId);
                entity.Property(x => x.OdsId).HasColumnName("ODSID").ValueGeneratedOnAdd();
                entity.Property(x => x.ClientId).HasColumnName("CID");
                entity.Property(x => x.ClientName).HasColumnName("Client").HasMaxLength(500);
                entity.Property(x => x.OtherDocsName).HasColumnName("OtherDocs");
                entity.Property(x => x.OtherDocsPath).HasColumnName("OtherDocsPath");
                entity.Property(x => x.CreatedDate).HasColumnType("date");
                entity.Property(x => x.CreatedById).HasColumnName("CreatedByID");
                entity.Property(x => x.CreatedByName).HasMaxLength(500);
                entity.Property(x => x.UpdatedDate).HasColumnType("date");
                entity.Property(x => x.UpdatedById).HasColumnName("UpdatedByID");
                entity.Property(x => x.UpdatedByName).HasMaxLength(500);
                entity.Property(x => x.TermDate).HasColumnType("date");
            });
            modelBuilder.Entity<ProcessMaster>(builder =>
            {
                builder.ToTable("TBL_PRACTICE_AREA_MASTER", "Conn");
                builder.HasKey(x => x.Id).HasName("PK_TBL_PRACTICE_AREA_MASTER");
                builder.Property(x => x.Id).HasColumnName("PrId").ValueGeneratedOnAdd();
                builder.Property(x => x.ProcessName).HasColumnName("Practice").HasMaxLength(500).IsRequired(false);
                builder.Property(x => x.Active).HasColumnType("int");
                builder.Property(x => x.CreatedOn).HasColumnType("datetime").HasDefaultValueSql("(getdate())");
                builder.Property(x => x.CreatedBy).HasColumnName("CreatedById");
                builder.Property(x => x.ModifiedOn).HasColumnType("datetime");
                builder.Property(x => x.ModifiedBy).HasColumnName("ModifiedById");
            });
            modelBuilder.Entity<RoleType>(entity =>
            {
                entity.ToTable("TBL_ROLETYPES", "Conn");
                entity.HasKey(x => x.RoleId);
                entity.Property(x => x.RoleId).HasColumnName("RoleID").ValueGeneratedOnAdd();
                entity.Property(x => x.RoleName).HasMaxLength(200).IsRequired();

            });
            modelBuilder.Entity<CAPALog>(entity =>
            {
                entity.ToTable("TBL_CAPA_LOG", "Conn");
                entity.HasKey(x => x.CAPAID);
                entity.Property(x => x.CAPAID).ValueGeneratedOnAdd();
            });
            modelBuilder.Entity<MiscellaneousMaster>(entity =>
            {
                entity.ToTable("Tbl_MiscellaneousMaster_Dig", "Conn");
                entity.HasKey(x => x.MiscellaneousId);
                entity.Property(x => x.MiscellaneousId).ValueGeneratedOnAdd();
                entity.Property(x => x.MasterType).HasMaxLength(100).IsUnicode(false).IsRequired();
                entity.Property(x => x.MasterCode).HasMaxLength(50).IsUnicode(false).IsRequired();
                entity.Property(x => x.MasterName).HasMaxLength(200).IsRequired();
                entity.Property(x => x.CreatedOn).HasColumnType("datetime");
                entity.Property(x => x.ModifiedOn).HasColumnType("datetime");
            });
            modelBuilder.Entity<CAPAErrorMaster>(entity => {

                entity.ToTable("TBL_CAPA_ERROR_MASTER", "Conn");
                entity.HasKey(x => x.ErrorId);
                entity.Property(x => x.ErrorId).ValueGeneratedOnAdd();
                entity.Property(x => x.ErrorName).HasMaxLength(200).IsRequired();
                entity.Property(x => x.ParentErrorId).IsRequired(false);
                entity.Property(x => x.SortOrder).HasDefaultValue(0).IsRequired();
                entity.Property(x => x.Active).HasDefaultValue(true).IsRequired();
                entity.Property(x => x.CreatedDate).HasDefaultValueSql("GETDATE()").IsRequired();
                entity.HasOne(x => x.ParentError).WithMany(x => x.ChildErrors).HasForeignKey(x => x.ParentErrorId).OnDelete(DeleteBehavior.Restrict).HasConstraintName("FK_CAPA_ERROR_MASTER_PARENT");
            });
            modelBuilder.Entity<TdsMenuListMaster>(entity =>
            {
                entity.ToTable("TBL_TDS_MenuLists_Master", "LHub");
                entity.HasKey(x => x.VId);
                entity.Property(x => x.VId).HasColumnName("VId").ValueGeneratedOnAdd();
                entity.Property(x => x.Training).HasMaxLength(200);
                entity.Property(x => x.ProcessTraining);
                entity.Property(x => x.Path).HasMaxLength(1000);
                entity.Property(x => x.VideoId).HasMaxLength(200);
                entity.Property(x => x.VFlag);
                entity.Property(x => x.OrderId);
                entity.Property(x => x.ModuleId);
                entity.Property(x => x.ParentId);
                entity.Property(x => x.Active);
            });

            modelBuilder.Entity<Agency>(entity =>
            {
                entity.ToTable("tbl_PRS_Agency", "Conn");
                entity.HasKey(x => x.AgencyID);
                entity.Property(x => x.AgencyID).HasColumnName("AgencyID").ValueGeneratedOnAdd();
                entity.Property(x => x.AgencyName).HasColumnName("AgencyName").HasColumnType("varchar(max)");
                entity.Property(x => x.Active).HasColumnName("Active").HasColumnType("int");
            });

            modelBuilder.Entity<Production>(entity =>
            {
                entity.ToTable("TBL_PRODUCTION", "dbo");
                entity.HasKey(x => x.ProductionId);

                entity.Property(x => x.ProductionId).HasColumnName("ProductionID").ValueGeneratedOnAdd();

                // Basic Production Details
                entity.Property(x => x.ClientId).HasColumnName("Client_ID");
                entity.Property(x => x.UserId).HasColumnName("User_ID");
                entity.Property(x => x.PrevProdId).HasColumnName("PrevProdID");
                entity.Property(x => x.ReceivedDate).HasColumnName("Received_date").HasColumnType("datetime");
                entity.Property(x => x.ProcessedDate).HasColumnName("Processed_date").HasColumnType("datetime");
                entity.Property(x => x.Process).HasColumnType("varchar(max)");
                entity.Property(x => x.SubProcess).HasColumnType("varchar(max)");
                entity.Property(x => x.ClientNameEmailSubject).HasColumnName("Client_Name_Email_Subject").HasColumnType("varchar(max)");
                entity.Property(x => x.Count);
                entity.Property(x => x.StartTime).HasColumnName("Start_Time").HasMaxLength(50).IsUnicode(false);
                entity.Property(x => x.EndTime).HasColumnName("End_Time").HasMaxLength(50).IsUnicode(false);
                entity.Property(x => x.ProcessTime).HasColumnName("Process_time").HasMaxLength(50).IsUnicode(false);
                entity.Property(x => x.Status).HasColumnType("varchar(max)");
                entity.Property(x => x.ProcessedBy).HasColumnName("Processed_By").HasColumnType("varchar(max)");
                entity.Property(x => x.ProcessComments).HasColumnName("Process_Comments").HasColumnType("varchar(max)");

                // Quality Control and Audit
                entity.Property(x => x.QcStart).HasColumnName("QC_Start").HasColumnType("varchar(max)");
                entity.Property(x => x.QcEnd).HasColumnName("QC_End").HasColumnType("varchar(max)");
                entity.Property(x => x.QcTime).HasColumnName("QC_Time").HasMaxLength(50).IsUnicode(false);
                entity.Property(x => x.QcCreatedBy).HasColumnName("QC_Createdby").HasMaxLength(50).IsUnicode(false);
                entity.Property(x => x.IssueDescription).HasColumnName("Issue_Description").HasColumnType("varchar(max)");
                entity.Property(x => x.QcCreatedDate).HasColumnName("QC_Createddate").HasColumnType("datetime");
                entity.Property(x => x.AuditError).HasColumnName("Audit_Error").HasMaxLength(50).IsUnicode(false);
                entity.Property(x => x.AuditErrorCount).HasColumnName("Audit_Error_Count");
                entity.Property(x => x.AuditStatus).HasColumnName("Audit_Status").HasMaxLength(50).IsUnicode(false);
                entity.Property(x => x.AuditPauseComments).HasColumnName("Audit_Pause_Comments").HasMaxLength(100).IsUnicode(false);
                entity.Property(x => x.AuditPrevProdId).HasColumnName("AuditPrevProdID").HasColumnType("varchar(max)");
                entity.Property(x => x.RootCause).HasColumnName("Root_Cause").HasColumnType("varchar(max)");
                entity.Property(x => x.CorrectivePreventiveAction).HasColumnName("Corrective_Preventive_Action").HasColumnType("varchar(max)");
                entity.Property(x => x.CorrectedOn).HasColumnName("Corrected_On").HasMaxLength(50).IsUnicode(false);
                entity.Property(x => x.NoOfErrors).HasColumnName("No_of_Errors").HasMaxLength(50).IsUnicode(false);
                entity.Property(x => x.InternalError).HasColumnName("Internal_Error").HasMaxLength(50).IsUnicode(false);
                entity.Property(x => x.ExternalError).HasColumnName("External_Error").HasMaxLength(50).IsUnicode(false);
                entity.Property(x => x.NoOfEmployeeAffected).HasColumnName("No_of_Employee_Affected").HasMaxLength(50).IsUnicode(false);

                // Common Fields
                entity.Property(x => x.Comments).HasColumnType("varchar(max)");
                entity.Property(x => x.Active);
                entity.Property(x => x.CreatedBy).HasColumnName("Createdby").HasMaxLength(50).IsUnicode(false);
                entity.Property(x => x.CreatedDate).HasColumnName("Createddate").HasColumnType("datetime");
                entity.Property(x => x.InsuredPayrollDate).HasColumnName("Insured_Payroll_Date").HasColumnType("datetime");
                entity.Property(x => x.EeName).HasColumnName("EE_Name").HasColumnType("varchar(max)");
                entity.Property(x => x.FileName).HasColumnName("File_Name").HasColumnType("varchar(max)");
                entity.Property(x => x.Queries).HasColumnType("varchar(max)");

                // SPLI Historical and Current Fields
                entity.Property(x => x.TaskType).HasColumnName("Task_Type").HasMaxLength(250).IsUnicode(false);
                entity.Property(x => x.Bdm).HasColumnName("BDM").HasMaxLength(300).IsUnicode();
                entity.Property(x => x.EstimatedPayroll).HasColumnName("Estimated_Payroll").HasPrecision(18, 2);
                entity.Property(x => x.Agency);

                // Additional Production Fields
                entity.Property(x => x.SpStdTime).HasColumnName("SP_Std_Time").HasColumnType("varchar(max)");
                entity.Property(x => x.AuditCount).HasColumnName("Audit_Count");
                entity.Property(x => x.QcDate).HasColumnName("QC_Date").HasColumnType("datetime");
                entity.Property(x => x.ProcessMin).HasColumnName("Process_Min");
                entity.Property(x => x.StdMin).HasColumnName("Std_Min");
                entity.Property(x => x.ActivityId).HasColumnName("Activity_ID").HasMaxLength(50).IsUnicode(false);
                entity.Property(x => x.PracticeArea).HasMaxLength(100).IsUnicode(false);
                entity.Property(x => x.Shift).HasMaxLength(20).IsUnicode(false);
                entity.Property(x => x.ProcessMinDecimal).HasColumnName("Process_Min_Decimal").HasPrecision(18, 2);
            });

            modelBuilder.Entity<ClientSop>(entity =>
            {
                entity.ToTable("TBL_SOP", "Conn");
                entity.HasKey(x => x.SopId);
                entity.Property(x => x.SopId).HasColumnName("SOPID").ValueGeneratedOnAdd();
                entity.Property(x => x.ClientId).HasColumnName("CID");
                entity.Property(x => x.ClientName).HasColumnName("Client");
                entity.Property(x => x.ProcessId).HasColumnName("PSID");
                entity.Property(x => x.ProcessName).HasColumnName("Process");
                entity.Property(x => x.SubProcessId).HasColumnName("SPID");
                entity.Property(x => x.SubProcessName).HasColumnName("SubProcess");
                entity.Property(x => x.ActivityId).HasColumnName("ActivityId");
                entity.Property(x => x.ActivityName).HasColumnName("ActivityName");
                entity.Property(x => x.SopName).HasColumnName("SOPName");
                entity.Property(x => x.SopPath).HasColumnName("SOPPath");
                entity.Property(x => x.CreatedDate).HasColumnName("CreatedDate");
                entity.Property(x => x.CreatedById).HasColumnName("CreatedByID");
                entity.Property(x => x.CreatedByName).HasColumnName("CreatedByName");
                entity.Property(x => x.UpdatedDate).HasColumnName("UpdatedDate");
                entity.Property(x => x.UpdatedById).HasColumnName("UpdatedByID");
                entity.Property(x => x.UpdatedByName).HasColumnName("UpdatedByName");
                entity.Property(x => x.TermDate).HasColumnName("TermDate");
                entity.Property(x => x.Active).HasColumnName("Active");

            });
            modelBuilder.Entity<TdsVideoPlaybackDig>(entity =>
            {
                entity.ToTable("TBL_TDS_Video_Playback_Dig", "LHub");
                entity.HasKey(x => x.PlaybackId);
                entity.Property(x => x.PlaybackId).ValueGeneratedNever();
                entity.Property(x => x.DurationSeconds).HasColumnType("float");
                entity.Property(x => x.LastPosition).HasColumnType("float");
                entity.Property(x => x.MaxValidatedPosition).HasColumnType("float");
                entity.Property(x => x.LastHeartbeatUtc).HasColumnType("datetime2(3)");
                entity.Property(x => x.CreatedOnUtc).HasColumnType("datetime2(3)");
            });

            modelBuilder.Entity<SoftSkillsArchive>(entity =>
            {
                entity.ToTable("Tbl_SoftSkills_Download_Info", "LHub");
                entity.HasKey(x => x.DownID);
                entity.Property(x => x.DownID).HasColumnName("DownID").ValueGeneratedOnAdd();
                entity.Property(x => x.MeetingName).HasMaxLength(500).IsUnicode();
                entity.Property(x => x.SubjectName).HasMaxLength(500).IsUnicode();
                entity.Property(x => x.Filename).HasMaxLength(100).IsUnicode();
                entity.Property(x => x.FilePath).HasColumnType("nvarchar(max)");
                entity.Property(x => x.OrderNo);
                entity.Property(x => x.CreatedDate).HasColumnType("datetime");
                entity.Property(x => x.Notes).HasColumnType("nvarchar(max)");
                entity.Property(x => x.CreatedBy).HasMaxLength(100).IsUnicode();
                entity.Property(x => x.Active);
            });

            modelBuilder.Entity<ClientProcessManager>(e =>
            {
                e.ToTable("tbl_ClientProcessManager_Dig", "Conn");
                e.HasKey(x => x.Id);
                e.Property(x => x.Id).ValueGeneratedOnAdd();
                e.HasIndex(x => new { x.ClientId, x.ProcessId, x.Active });
            });

            modelBuilder.Entity<UserClientAssign>(e =>
            {
                e.ToTable("TBL_USER_CLIENT_ASSIGN", "Conn");
                e.HasKey(x => x.Cid);
                e.Property(x => x.Cid).HasColumnName("CID").ValueGeneratedOnAdd();
                e.Property(x => x.UserId).HasColumnName("UserID");
                e.Property(x => x.ClientId).HasColumnName("ClientID");
                e.Property(x => x.CreatedDate).HasColumnName("Createddate");
            });
        }
    }
}
 