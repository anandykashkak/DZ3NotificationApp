using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.IO;
namespace NotificationApp
{
    public partial class Form1 : Form
    {
        private readonly IEnumerable<INotificationService> _services;
        private readonly ILogger _logger;
        public Form1(IEnumerable<INotificationService> services, ILogger logger)
        {
            InitializeComponent();
            _services = services;
            _logger = logger;
            if (_logger is UiLogger uiLogger)
            {
                uiLogger.OnLog += DisplayLog;
            }
            cmbService.Items.Clear();
            foreach (var service in _services)
            {
                cmbService.Items.Add(service.ServiceType);
            }
            if (cmbService.Items.Count > 0) cmbService.SelectedIndex = 0;
        }
        private void btnSend_Click_1(object sender, EventArgs e)
        {
            string message = txtMessage.Text;
            if (message.ToLower() == "вайб")
            {
                this.BackColor = Color.MediumPurple;
                MessageBox.Show("Вайб-кодинг успешно активирован!", "Пасхалка");
                this.BackColor = SystemColors.Control;
                return;
            }
            if (string.IsNullOrWhiteSpace(message))
            {
                _logger.Log("Попытка отправки пустого текста", "System", true);
                MessageBox.Show("Ошибка: Сообщение не может быть пустым!", "Внимание");
                return;
            }
            var selectedType = cmbService.SelectedItem?.ToString();
            var service = _services.FirstOrDefault(s => s.ServiceType == selectedType);
            if (service != null)
            {
                try
                {
                    var senderObj = new NotificationSender(service);
                    senderObj.SendNotification(message);
                }
                catch (Exception ex)
                {
                    _logger.Log($"Ошибка: {ex.Message}", selectedType, true);
                    MessageBox.Show($"Произошла ошибка при отправке: {ex.Message}", "Сбой");
                }
            }
        }
        private void DisplayLog(string message, string type, bool isError)
        {
            string time = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            try { File.AppendAllText("log.txt", $"[{time}] [{type}] [{message}] (Error: {isError}){Environment.NewLine}"); } catch { }
            rtbLogs.SelectionColor = isError ? Color.Red : Color.DarkGreen;
            rtbLogs.AppendText($"[{time}] [{type}]: {message}{Environment.NewLine}");
            rtbLogs.ScrollToCaret();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
        }
        private void label3_Click(object sender, EventArgs e)
        {
        }
        private void label2_Click(object sender, EventArgs e)
        {
        }
        private void rtbLogs_TextChanged(object sender, EventArgs e)
        {
        }
        private void cmbService_SelectedIndexChanged(object sender, EventArgs e)
        {
        }
        private void txtMessage_TextChanged(object sender, EventArgs e)
        {
        }
    }
    public interface INotificationService { string ServiceType { get; } void Send(string message); }
    public interface ILogger { void Log(string message, string type = "System", bool isError = false); }
    public class EmailService : INotificationService
    {
        private readonly ILogger _logger;
        public string ServiceType => "Email";
        public EmailService(ILogger logger) => _logger = logger;
        public void Send(string message) { _logger.Log(message, ServiceType); MessageBox.Show("Email: " + message); }
    }
    public class SmsService : INotificationService
    {
        private readonly ILogger _logger;
        private readonly Random _rnd = new Random();
        public string ServiceType => "SMS";
        public SmsService(ILogger logger) => _logger = logger;
        public void Send(string message)
        {
            if (_rnd.Next(0, 3) == 0) throw new Exception("Сбой SMS-шлюза!");
            _logger.Log(message, ServiceType);
            MessageBox.Show("SMS: " + message);
        }
    }
    public class PushNotificationService : INotificationService
    {
        private readonly ILogger _logger;
        public string ServiceType => "Push";
        public PushNotificationService(ILogger logger) => _logger = logger;
        public void Send(string message) { _logger.Log(message, ServiceType); MessageBox.Show("Push: " + message); }
    }
    public class NotificationSender
    {
        private readonly INotificationService _service;
        public NotificationSender(INotificationService service) => _service = service;
        public void SendNotification(string message) => _service.Send(message);
    }
    public class UiLogger : ILogger
    {
        public event Action<string, string, bool> OnLog;
        public void Log(string message, string type = "System", bool isError = false) => OnLog?.Invoke(message, type, isError);
    }
}