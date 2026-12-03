using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Lab6.Domain.Entities;
using Lab6.Domain.Enums;
using Lab6.Services;

namespace Lab6.Presentation;

public sealed class MainForm : Form
{
    private readonly HospitalService _service;
    private readonly string _dataFilePath;

    private readonly ComboBox _departmentBox = CreateCombo();
    private readonly ComboBox _dutyDoctorBox = CreateCombo();
    private readonly ComboBox _attendingDoctorBox = CreateCombo();
    private readonly TextBox _patientNameBox = CreateTextBox();
    private readonly DateTimePicker _birthDatePicker = new() { Format = DateTimePickerFormat.Short, MaxDate = DateTime.Today, Value = new DateTime(1990, 1, 1), Width = 220 };
    private readonly TextBox _phoneBox = CreateTextBox();
    private readonly TextBox _addressBox = CreateTextBox();
    private readonly TextBox _diagnosisBox = CreateTextBox();

    private readonly ComboBox _recordBox = CreateCombo();
    private readonly ComboBox _appointmentTypeBox = CreateCombo();
    private readonly ComboBox _medicationFormBox = CreateCombo();
    private readonly TextBox _appointmentNameBox = CreateTextBox();
    private readonly TextBox _appointmentDescriptionBox = CreateTextBox();
    private readonly NumericUpDown _injectionCountBox = new() { Minimum = 1, Maximum = 1000, Value = 1, Width = 220 };
    private readonly TextBox _dosageBox = CreateTextBox();
    private readonly NumericUpDown _durationDaysBox = new() { Minimum = 1, Maximum = 365, Value = 5, Width = 220 };

    private readonly ComboBox _actionRecordBox = CreateCombo();
    private readonly ComboBox _actionAppointmentBox = CreateCombo();
    private readonly ComboBox _performerBox = CreateCombo();
    private readonly TextBox _executionNotesBox = CreateTextBox();

    private readonly ComboBox _ehrRecordBox = CreateCombo();
    private readonly TextBox _ehrDetailsBox = new() { Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Vertical, Dock = DockStyle.Fill, Font = new Font("Consolas", 10) };

    public MainForm(HospitalService service, string dataFilePath)
    {
        _service = service ?? throw new ArgumentNullException(nameof(service));
        _dataFilePath = dataFilePath;
        Text = "Lab6 — Информационная система «Больница»";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(1000, 720);
        Size = new Size(1180, 820);
        Font = new Font("Segoe UI", 9.5f);

        var tabs = new TabControl { Dock = DockStyle.Fill };
        tabs.TabPages.Add(BuildAdmissionTab());
        tabs.TabPages.Add(BuildAppointmentTab());
        tabs.TabPages.Add(BuildExecutionTab());
        tabs.TabPages.Add(BuildMedicalRecordTab());
        Controls.Add(tabs);

        _departmentBox.SelectedIndexChanged += (_, _) => RefreshAttendingDoctors();
        _appointmentTypeBox.SelectedIndexChanged += (_, _) => UpdateAppointmentFields();
        _medicationFormBox.SelectedIndexChanged += (_, _) => UpdateAppointmentFields();
        _actionRecordBox.SelectedIndexChanged += (_, _) => RefreshActionAppointments();
        _actionAppointmentBox.SelectedIndexChanged += (_, _) => RefreshPerformers();
        _ehrRecordBox.SelectedIndexChanged += (_, _) => ShowSelectedMedicalRecord();

        RefreshAll();
    }

    private TabPage BuildAdmissionTab()
    {
        var page = new TabPage("Госпитализация");
        var panel = CreatePagePanel();
        panel.Controls.Add(CreateHeader("Первичный осмотр и оформление ЭМК"));
        panel.Controls.Add(CreateLabeledControl("ФИО пациента", _patientNameBox));
        panel.Controls.Add(CreateLabeledControl("Дата рождения", _birthDatePicker));
        panel.Controls.Add(CreateLabeledControl("Телефон", _phoneBox));
        panel.Controls.Add(CreateLabeledControl("Адрес", _addressBox));
        panel.Controls.Add(CreateLabeledControl("Отделение", _departmentBox));
        panel.Controls.Add(CreateLabeledControl("Дежурный врач (первичный осмотр)", _dutyDoctorBox));
        panel.Controls.Add(CreateLabeledControl("Лечащий врач отделения", _attendingDoctorBox));
        panel.Controls.Add(CreateLabeledControl("Диагноз при поступлении", _diagnosisBox));
        var admitButton = CreateButton("Госпитализировать и создать ЭМК");
        admitButton.Click += AdmitPatient;
        panel.Controls.Add(admitButton);
        panel.Controls.Add(CreateHint("При госпитализации создаётся электронная медицинская карта, пациент направляется в отделение и закрепляется за лечащим врачом."));
        page.Controls.Add(panel);
        return page;
    }

    private TabPage BuildAppointmentTab()
    {
        var page = new TabPage("Назначения врача");
        var panel = CreatePagePanel();
        panel.Controls.Add(CreateHeader("Лечение и назначения лечащего врача"));
        panel.Controls.Add(CreateLabeledControl("Открытая ЭМК пациента", _recordBox));
        _appointmentTypeBox.Items.AddRange(new object[] { "Медикаментозное", "Диагностическое", "Профилактическое" });
        _appointmentTypeBox.SelectedIndex = 0;
        panel.Controls.Add(CreateLabeledControl("Тип назначения", _appointmentTypeBox));
        _medicationFormBox.Items.AddRange(new object[] { "Инъекция", "Таблетки" });
        _medicationFormBox.SelectedIndex = 0;
        panel.Controls.Add(CreateLabeledControl("Форма препарата", _medicationFormBox));
        panel.Controls.Add(CreateLabeledControl("Препарат / исследование / процедура", _appointmentNameBox));
        panel.Controls.Add(CreateLabeledControl("Описание / способ выполнения", _appointmentDescriptionBox));
        panel.Controls.Add(CreateLabeledControl("Количество инъекций", _injectionCountBox));
        panel.Controls.Add(CreateLabeledControl("Дозировка таблеток", _dosageBox));
        panel.Controls.Add(CreateLabeledControl("Дней приёма таблеток", _durationDaysBox));
        var addButton = CreateButton("Добавить назначение в ЭМК");
        addButton.Click += AddAppointment;
        panel.Controls.Add(addButton);
        panel.Controls.Add(CreateHint("Медикаментозные назначения выполняют медсёстры. Диагностические и профилактические назначения выполняет лечащий врач."));
        page.Controls.Add(panel);
        UpdateAppointmentFields();
        return page;
    }

    private TabPage BuildExecutionTab()
    {
        var page = new TabPage("Выполнение и выписка");
        var panel = CreatePagePanel();
        panel.Controls.Add(CreateHeader("Отметка о выполнении назначений и выписка"));
        panel.Controls.Add(CreateLabeledControl("Открытая ЭМК пациента", _actionRecordBox));
        panel.Controls.Add(CreateLabeledControl("Невыполненное назначение", _actionAppointmentBox));
        panel.Controls.Add(CreateLabeledControl("Сотрудник, выполнивший назначение", _performerBox));
        panel.Controls.Add(CreateLabeledControl("Результат / отметка о выполнении", _executionNotesBox));
        var completeButton = CreateButton("Отметить назначение выполненным");
        completeButton.Click += CompleteAppointment;
        panel.Controls.Add(completeButton);
        var dischargeButton = CreateButton("Выписать пациента и сформировать эпикриз");
        dischargeButton.Click += DischargePatient;
        panel.Controls.Add(dischargeButton);
        panel.Controls.Add(CreateHint("Для медикаментозного назначения доступен персонал сестринского отделения. Для остальных назначений — лечащий врач."));
        page.Controls.Add(panel);
        return page;
    }

    private TabPage BuildMedicalRecordTab()
    {
        var page = new TabPage("Электронная медицинская карта");
        var panel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(18) };
        var header = CreateHeader("Просмотр ЭМК и истории назначений");
        header.Dock = DockStyle.Top;
        header.Height = 42;
        _ehrRecordBox.Dock = DockStyle.Top;
        _ehrRecordBox.Height = 34;
        _ehrRecordBox.Margin = new Padding(0, 8, 0, 12);
        _ehrDetailsBox.Dock = DockStyle.Fill;
        panel.Controls.Add(_ehrDetailsBox);
        panel.Controls.Add(_ehrRecordBox);
        panel.Controls.Add(header);
        page.Controls.Add(panel);
        return page;
    }

    private void AdmitPatient(object? sender, EventArgs e)
    {
        try
        {
            var department = _departmentBox.SelectedItem as Department ?? throw new InvalidOperationException("Выберите отделение.");
            var dutyDoctor = _dutyDoctorBox.SelectedItem as Doctor ?? throw new InvalidOperationException("Выберите дежурного врача.");
            var attendingDoctor = _attendingDoctorBox.SelectedItem as Doctor ?? throw new InvalidOperationException("Выберите лечащего врача.");
            var patient = new Patient
            {
                FullName = _patientNameBox.Text.Trim(),
                DateOfBirth = _birthDatePicker.Value.Date,
                PhoneNumber = _phoneBox.Text.Trim(),
                Address = _addressBox.Text.Trim()
            };
            var record = _service.AdmitPatient(patient, department.Id, dutyDoctor.Id, attendingDoctor.Id, _diagnosisBox.Text);
            MessageBox.Show($"Пациент госпитализирован. ЭМК создана.\nНомер ЭМК: {record.Id}", "Госпитализация", MessageBoxButtons.OK, MessageBoxIcon.Information);
            _patientNameBox.Clear(); _phoneBox.Clear(); _addressBox.Clear(); _diagnosisBox.Clear();
            RefreshAll();
        }
        catch (Exception exception) { ShowError(exception); }
    }

    private void AddAppointment(object? sender, EventArgs e)
    {
        try
        {
            var option = _recordBox.SelectedItem as RecordOption ?? throw new InvalidOperationException("Выберите ЭМК.");
            var doctor = _service.GetDoctor(option.Record.AttendingDoctorId)
                ?? throw new InvalidOperationException("Лечащий врач не найден.");
            var name = _appointmentNameBox.Text.Trim();
            var description = _appointmentDescriptionBox.Text.Trim();
            switch (_appointmentTypeBox.SelectedIndex)
            {
                case 0:
                    var form = _medicationFormBox.SelectedIndex == 1 ? MedicationForm.Tablets : MedicationForm.Injection;
                    _service.CreateMedicationAppointment(
                        option.Record.Id, doctor.Id, form, name, description,
                        (int)_injectionCountBox.Value, _dosageBox.Text, (int)_durationDaysBox.Value);
                    break;
                case 1:
                    _service.CreateDiagnosticAppointment(option.Record.Id, doctor.Id, name, description);
                    break;
                case 2:
                    _service.CreatePreventiveAppointment(option.Record.Id, doctor.Id, name, description);
                    break;
                default:
                    throw new InvalidOperationException("Выберите тип назначения.");
            }
            _appointmentNameBox.Clear(); _appointmentDescriptionBox.Clear(); _dosageBox.Clear();
            RefreshAll();
            MessageBox.Show("Назначение добавлено в электронную медицинскую карту.", "Назначение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception exception) { ShowError(exception); }
    }

    private void CompleteAppointment(object? sender, EventArgs e)
    {
        try
        {
            var record = _actionRecordBox.SelectedItem as RecordOption ?? throw new InvalidOperationException("Выберите ЭМК.");
            var appointment = _actionAppointmentBox.SelectedItem as AppointmentOption ?? throw new InvalidOperationException("Выберите назначение.");
            var employee = _performerBox.SelectedItem as Employee ?? throw new InvalidOperationException("Выберите сотрудника.");
            _service.CompleteAppointment(record.Record.Id, appointment.Appointment.Id, employee.Id, _executionNotesBox.Text);
            _executionNotesBox.Clear();
            RefreshAll();
            MessageBox.Show("Выполнение назначения записано в ЭМК.", "Назначение выполнено", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception exception) { ShowError(exception); }
    }

    private void DischargePatient(object? sender, EventArgs e)
    {
        try
        {
            var option = _actionRecordBox.SelectedItem as RecordOption ?? throw new InvalidOperationException("Выберите ЭМК.");
            var epicrisis = _service.DischargePatient(option.Record.Id, option.Record.AttendingDoctorId);
            var text = _service.FormatEpicrisis(epicrisis);
            using var dialog = new SaveFileDialog
            {
                Title = "Сохранить выписной эпикриз",
                Filter = "Текстовый файл (*.txt)|*.txt|Все файлы (*.*)|*.*",
                FileName = $"Epicrisis_{SanitizeFileName(epicrisis.PatientFullName)}_{DateTime.Now:yyyyMMdd}.txt"
            };
            if (dialog.ShowDialog(this) == DialogResult.OK)
                File.WriteAllText(dialog.FileName, text, System.Text.Encoding.UTF8);
            MessageBox.Show(text, "Выписной эпикриз", MessageBoxButtons.OK, MessageBoxIcon.Information);
            RefreshAll();
        }
        catch (Exception exception) { ShowError(exception); }
    }

    private void RefreshAll()
    {
        Bind(_departmentBox, _service.GetDepartments());
        Bind(_dutyDoctorBox, _service.GetOnDutyDoctors());
        RefreshAttendingDoctors();
        BindRecords(_recordBox, _service.GetOpenMedicalRecords());
        BindRecords(_actionRecordBox, _service.GetOpenMedicalRecords());
        RefreshActionAppointments();
        BindRecords(_ehrRecordBox, _service.GetMedicalRecords());
        ShowSelectedMedicalRecord();
        Text = $"Lab6 — Информационная система «Больница» | данные: {_dataFilePath}";
    }

    private void RefreshAttendingDoctors()
    {
        if (_departmentBox.SelectedItem is not Department department)
        {
            Bind(_attendingDoctorBox, Array.Empty<Doctor>());
            return;
        }
        Bind(_attendingDoctorBox, _service.GetDoctorsByDepartment(department.Id));
    }

    private void RefreshActionAppointments()
    {
        if (_actionRecordBox.SelectedItem is not RecordOption recordOption)
        {
            _actionAppointmentBox.DataSource = null;
            _performerBox.DataSource = null;
            return;
        }
        var record = _service.GetMedicalRecord(recordOption.Record.Id);
        var options = record?.Appointments.Where(a => !a.IsCompleted)
            .Select(a => new AppointmentOption(recordOption, a)).ToList() ?? new List<AppointmentOption>();
        _actionAppointmentBox.DataSource = null;
        _actionAppointmentBox.DataSource = options;
        RefreshPerformers();
    }

    private void RefreshPerformers()
    {
        if (_actionRecordBox.SelectedItem is not RecordOption recordOption || _actionAppointmentBox.SelectedItem is not AppointmentOption appointmentOption)
        {
            _performerBox.DataSource = null;
            return;
        }
        if (appointmentOption.Appointment is Lab6.Domain.Entities.MedicationAppointment)
            Bind<Employee>(_performerBox, _service.GetNursesByDepartment(recordOption.Record.DepartmentId));
        else
            Bind<Employee>(_performerBox, _service.GetDoctorsByDepartment(recordOption.Record.DepartmentId).Where(d => d.Id == recordOption.Record.AttendingDoctorId).ToArray());
    }

    private void ShowSelectedMedicalRecord()
    {
        if (_ehrRecordBox.SelectedItem is not RecordOption option)
        {
            _ehrDetailsBox.Clear();
            return;
        }
        var record = _service.GetMedicalRecord(option.Record.Id);
        if (record is null) { _ehrDetailsBox.Clear(); return; }
        var patient = _service.GetPatient(record.PatientId);
        var department = _service.GetDepartment(record.DepartmentId);
        var dutyDoctor = _service.GetDoctor(record.AdmittingDoctorId);
        var attendingDoctor = _service.GetDoctor(record.AttendingDoctorId);
        var lines = new List<string>
        {
            "ЭЛЕКТРОННАЯ МЕДИЦИНСКАЯ КАРТА",
            new string('=', 64),
            $"Статус: {(record.IsActive ? "На лечении" : "Выписан")}",
            $"Пациент: {patient?.FullName}",
            $"Дата рождения: {patient?.DateOfBirth:dd.MM.yyyy}",
            $"Телефон: {patient?.PhoneNumber}",
            $"Адрес: {patient?.Address}",
            $"Отделение: {department?.Name}",
            $"Поступление: {record.AdmissionDate:dd.MM.yyyy HH:mm}",
            $"Выписка: {(record.DischargeDate.HasValue ? record.DischargeDate.Value.ToString("dd.MM.yyyy HH:mm") : "—")}",
            $"Диагноз при поступлении: {record.InitialDiagnosis}",
            $"Дежурный врач: {dutyDoctor?.FullName}",
            $"Лечащий врач: {attendingDoctor?.FullName}",
            "",
            "НАЗНАЧЕНИЯ:"
        };
        if (record.Appointments.Count == 0) lines.Add("Назначений пока нет.");
        foreach (var appointment in record.Appointments.OrderBy(a => a.CreatedAt))
        {
            lines.Add($"[{(appointment.IsCompleted ? "ВЫПОЛНЕНО" : "ОЖИДАЕТ")}] {GetAppointmentTitle(appointment)}");
            lines.Add($"   Создано: {appointment.CreatedAt:dd.MM.yyyy HH:mm}; описание: {appointment.Description}");
            if (appointment.IsCompleted)
                lines.Add($"   Выполнено: {appointment.PerformedAt:dd.MM.yyyy HH:mm}; отметка: {appointment.ExecutionNotes}");
        }
        _ehrDetailsBox.Text = string.Join(Environment.NewLine, lines);
    }

    private void UpdateAppointmentFields()
    {
        var medicationSelected = _appointmentTypeBox.SelectedIndex == 0;
        var injectionSelected = _medicationFormBox.SelectedIndex == 0;
        _medicationFormBox.Enabled = medicationSelected;
        _injectionCountBox.Enabled = medicationSelected && injectionSelected;
        _dosageBox.Enabled = medicationSelected && !injectionSelected;
        _durationDaysBox.Enabled = medicationSelected && !injectionSelected;
        _appointmentNameBox.PlaceholderText = medicationSelected ? "Название препарата" : _appointmentTypeBox.SelectedIndex == 1 ? "Например: УЗИ" : "Например: лечебная физкультура";
    }

    private static string GetAppointmentTitle(Appointment appointment) => appointment switch
    {
        Lab6.Domain.Entities.MedicationAppointment m => m.Form == MedicationForm.Injection
            ? $"Медикаментозное — инъекция: {m.MedicationName} (количество: {m.InjectionCount})"
            : $"Медикаментозное — таблетки: {m.MedicationName}, {m.Dosage}, {m.DurationDays} дн.",
        Lab6.Domain.Entities.DiagnosticAppointment d => $"Диагностическое — {d.ExaminationName}",
        Lab6.Domain.Entities.PreventiveAppointment p => $"Профилактическое — {p.ProcedureName}",
        _ => appointment.Description
    };

    private static void Bind<T>(ComboBox comboBox, IEnumerable<T> items) where T : class
    {
        comboBox.DataSource = null;
        comboBox.DataSource = items.ToList();
    }

    private void BindRecords(ComboBox comboBox, IEnumerable<MedicalRecord> records)
    {
        var options = records.Select(record => new RecordOption(
            record,
            _service.GetPatient(record.PatientId)?.FullName ?? "Пациент не найден")).ToList();
        comboBox.DataSource = null;
        comboBox.DataSource = options;
    }

    private sealed class RecordOption
    {
        public RecordOption(MedicalRecord record, string patientName)
        {
            Record = record;
            PatientName = patientName;
        }
        public MedicalRecord Record { get; }
        public string PatientName { get; }
        public override string ToString() => $"{PatientName} | {Record.InitialDiagnosis} | {Record.AdmissionDate:dd.MM.yyyy}";
    }

    private sealed class AppointmentOption(RecordOption record, Appointment appointment)
    {
        public RecordOption Record { get; } = record;
        public Appointment Appointment { get; } = appointment;
        public override string ToString() => GetAppointmentTitle(Appointment);
    }

    private static FlowLayoutPanel CreatePagePanel() => new()
    {
        Dock = DockStyle.Fill,
        AutoScroll = true,
        FlowDirection = FlowDirection.TopDown,
        WrapContents = false,
        Padding = new Padding(24)
    };

    private static Label CreateHeader(string text) => new()
    {
        Text = text,
        AutoSize = true,
        Font = new Font("Segoe UI", 16, FontStyle.Bold),
        Margin = new Padding(0, 0, 0, 18)
    };

    private static Control CreateLabeledControl(string label, Control control)
    {
        var container = new Panel { Width = 760, Height = 62, Margin = new Padding(0, 2, 0, 8) };
        var caption = new Label { Text = label, AutoSize = true, Location = new Point(0, 0), Font = new Font("Segoe UI", 9, FontStyle.Bold) };
        control.Location = new Point(0, 23);
        control.Width = 560;
        if (control is TextBox textBox) textBox.PlaceholderText = label;
        container.Controls.Add(caption);
        container.Controls.Add(control);
        return container;
    }

    private static Label CreateHint(string text) => new()
    {
        Text = text,
        AutoSize = true,
        MaximumSize = new Size(760, 0),
        ForeColor = Color.DimGray,
        Margin = new Padding(0, 14, 0, 0)
    };

    private static Button CreateButton(string text) => new()
    {
        Text = text,
        AutoSize = true,
        MinimumSize = new Size(300, 42),
        Font = new Font("Segoe UI", 10, FontStyle.Bold),
        Margin = new Padding(0, 14, 0, 12)
    };

    private static ComboBox CreateCombo() => new()
    {
        DropDownStyle = ComboBoxStyle.DropDownList,
        Width = 560
    };

    private static TextBox CreateTextBox() => new() { Width = 560 };

    private static string SanitizeFileName(string value)
    {
        foreach (var invalid in Path.GetInvalidFileNameChars()) value = value.Replace(invalid, '_');
        return string.IsNullOrWhiteSpace(value) ? "Patient" : value.Replace(' ', '_');
    }

    private void ShowError(Exception exception)
    {
        MessageBox.Show(exception.Message, "Операция не выполнена", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}
