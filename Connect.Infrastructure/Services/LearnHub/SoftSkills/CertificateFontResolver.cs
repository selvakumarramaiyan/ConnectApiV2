using PdfSharp.Fonts;

namespace Connect.Infrastructure.Services.LearnHub.SoftSkills
{
    public sealed class CertificateFontResolver : IFontResolver
    {
        private const string RegularFace = "Certificate-Regular";
        private const string BoldFace = "Certificate-Bold";

        private readonly byte[] _regularFont;
        private readonly byte[] _boldFont;

        public CertificateFontResolver(string fontsDirectory)
        {
            var regularPath = Path.Combine(
                fontsDirectory,
                "Certificate-Regular.ttf");

            var boldPath = Path.Combine(
                fontsDirectory,
                "Certificate-Bold.ttf");

            if (!File.Exists(regularPath))
            {
                throw new FileNotFoundException(
                    "Certificate regular font was not found.",
                    regularPath);
            }

            if (!File.Exists(boldPath))
            {
                throw new FileNotFoundException(
                    "Certificate bold font was not found.",
                    boldPath);
            }

            _regularFont = File.ReadAllBytes(regularPath);
            _boldFont = File.ReadAllBytes(boldPath);
        }

        public string DefaultFontName => "Certificate";

        public FontResolverInfo? ResolveTypeface(
            string familyName,
            bool isBold,
            bool isItalic)
        {
            if (!string.Equals(
                familyName,
                "Certificate",
                StringComparison.OrdinalIgnoreCase))
            {
                return null;
            }

            return new FontResolverInfo(
                isBold ? BoldFace : RegularFace);
        }

        public byte[]? GetFont(string faceName)
        {
            return faceName switch
            {
                RegularFace => _regularFont,
                BoldFace => _boldFont,
                _ => null
            };
        }
    }
}
