using Newtonsoft.Json;

namespace MarsAutomation.Utilities
{

    public class Credentials
    {
        public string Email    { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    public class EducationData
    {
        public string University { get; set; } = string.Empty;
        public string Country    { get; set; } = string.Empty;
        public string Title      { get; set; } = string.Empty;
        public string Degree     { get; set; } = string.Empty;
        public string Year       { get; set; } = string.Empty;
    }

    public class EducationSection
    {
        public EducationData Valid            { get; set; } = new();
        public EducationData ValidAlt         { get; set; } = new();
        public string        EditedUniversity { get; set; } = string.Empty;
        public string        EditedTitle      { get; set; } = string.Empty;
        public string        CancelUniversity { get; set; } = string.Empty;
        public EducationData Invalid          { get; set; } = new();
    }

    public class CertificationData
    {
        public string Name { get; set; } = string.Empty;
        public string From { get; set; } = string.Empty;
        public string Year { get; set; } = string.Empty;
    }

    public class CertificationSection
    {
        public CertificationData Valid { get; set; } = new();
        public CertificationData ValidAlt { get; set; } = new();
        public string EditedYear { get; set; } = string.Empty;
        public string EditedYearAlt { get; set; } = string.Empty;
        public string CancelName { get; set; } = string.Empty;
        public List<CertificationData> Invalid { get; set; } = new();
    }

    public class ExpectedMessages
    {
        public string EducationAdded             { get; set; } = string.Empty;
        public string EducationUpdated           { get; set; } = string.Empty;
        public string EducationDeleted           { get; set; } = string.Empty;
        public string EducationAlreadyExists     { get; set; } = string.Empty;
        public string PleaseEnterAllFields       { get; set; } = string.Empty;
        public string CertificationAdded { get; set; } = string.Empty;
        public string CertificationUpdated { get; set; } = string.Empty;
        public string CertificationDeleted { get; set; } = string.Empty;
        public string CertificationAlreadyExists { get; set; } = string.Empty;
        public string PleaseEnterCertFields { get; set; } = string.Empty;
    }

    public class TestDataModel
    {
        public string               BaseUrl          { get; set; } = string.Empty;
        public Credentials          Credentials      { get; set; } = new();
        public EducationSection     Education        { get; set; } = new();
        public CertificationSection Certification { get; set; } = new();
        public ExpectedMessages     ExpectedMessages { get; set; } = new();
    }

    public static class JsonReader
    {
        private static readonly string FilePath = Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory,
            "TestData",
            "testData.json"
        );

        private static TestDataModel? _cache;

        public static TestDataModel Load()
        {
            if (_cache != null) return _cache;

            if (!File.Exists(FilePath))
                throw new FileNotFoundException(
                    $"Test data file not found.\nExpected: {FilePath}");

            var json = File.ReadAllText(FilePath);
            _cache   = JsonConvert.DeserializeObject<TestDataModel>(json)
                       ?? throw new InvalidDataException(
                           "testData.json could not be deserialised.");
            return _cache;
        }
    }
}
