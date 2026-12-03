using System.Text.Json;
using System.Text.Json.Serialization;

namespace Lab6.DataAccess;

internal sealed class JsonFileStorage
{
    private readonly object _sync = new();
    private readonly JsonSerializerOptions _options = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true
    };

    public JsonFileStorage(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath)) throw new ArgumentException("Путь к файлу данных не задан.", nameof(filePath));
        FilePath = Path.GetFullPath(filePath);
        _options.Converters.Add(new JsonStringEnumConverter());
    }

    public string FilePath { get; }

    public TResult Read<TResult>(Func<HospitalData, TResult> action)
    {
        lock (_sync)
        {
            return action(Load());
        }
    }

    public TResult Write<TResult>(Func<HospitalData, TResult> action)
    {
        lock (_sync)
        {
            var data = Load();
            var result = action(data);
            Save(data);
            return result;
        }
    }

    public void Write(Action<HospitalData> action) => Write(data =>
    {
        action(data);
        return true;
    });

    private HospitalData Load()
    {
        if (!File.Exists(FilePath)) return new HospitalData();
        try
        {
            using var stream = File.OpenRead(FilePath);
            return JsonSerializer.Deserialize<HospitalData>(stream, _options) ?? new HospitalData();
        }
        catch (JsonException exception)
        {
            throw new InvalidDataException($"Файл данных больницы повреждён или имеет неверный формат: {FilePath}", exception);
        }
    }

    private void Save(HospitalData data)
    {
        var directory = Path.GetDirectoryName(FilePath);
        if (!string.IsNullOrEmpty(directory)) Directory.CreateDirectory(directory);
        var temporaryPath = FilePath + ".tmp";
        try
        {
            using (var stream = new FileStream(temporaryPath, FileMode.Create, FileAccess.Write, FileShare.None))
            {
                JsonSerializer.Serialize(stream, data, _options);
                stream.Flush(true);
            }
            File.Move(temporaryPath, FilePath, true);
        }
        finally
        {
            if (File.Exists(temporaryPath)) File.Delete(temporaryPath);
        }
    }
}

internal sealed class HospitalData
{
    public HospitalData() { }

    public List<Lab6.Domain.Entities.Patient> Patients { get; set; } = new();
    public List<Lab6.Domain.Entities.Department> Departments { get; set; } = new();
    public List<Lab6.Domain.Entities.Doctor> Doctors { get; set; } = new();
    public List<Lab6.Domain.Entities.Nurse> Nurses { get; set; } = new();
    public List<Lab6.Domain.Entities.MedicalRecord> MedicalRecords { get; set; } = new();
}
