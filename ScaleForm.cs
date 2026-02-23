using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ScaleReaderApp
{
    public partial class ScaleForm : Form
    {
        private class WeightRecord
        {
            public DateTime Timestamp { get; set; }
            public double Weight { get; set; }
        }

        private SerialPort serialPort;
        private bool isMockMode = true;
        private Random random = new Random();
        private System.Windows.Forms.Timer mockTimer;
        private List<WeightRecord> weightHistory = new List<WeightRecord>();

        public ScaleForm()
        {
            InitializeComponent();
            SetupDataGridView();
            LoadAvailablePorts();
            LoadBaudRates();
            InitializeSerialPort();
            InitializeMockTimer();
            UpdateConnectionStatus();
        }

        private void SetupDataGridView()
        {
            historyDataGridView.Columns.Clear();
            historyDataGridView.Columns.Add("Timestamp", "Timestamp");
            historyDataGridView.Columns.Add("Weight", "Weight (kg)");
            historyDataGridView.Columns["Timestamp"].Width = 200;
            historyDataGridView.Columns["Weight"].Width = 100;
        }

        private void LoadAvailablePorts()
        {
            comPortComboBox.Items.Clear();
            comPortComboBox.Items.AddRange(SerialPort.GetPortNames());
            if (comPortComboBox.Items.Count > 0)
                comPortComboBox.SelectedIndex = 0;
        }

        private void LoadBaudRates()
        {
            int[] commonBaudRates = { 9600, 19200, 38400, 57600, 115200 };
            baudRateComboBox.Items.Clear();
            foreach (var rate in commonBaudRates)
                baudRateComboBox.Items.Add(rate);
            baudRateComboBox.SelectedItem = 9600;
        }

        private void ModeRadio_CheckedChanged(object sender, EventArgs e)
        {
            isMockMode = mockModeRadio.Checked;
            comPortComboBox.Enabled = !isMockMode;
            baudRateComboBox.Enabled = !isMockMode;
            connectButton.Enabled = !isMockMode;

            if (isMockMode && serialPort.IsOpen)
            {
                serialPort.Close();
                connectButton.Text = "Connect";
                connectButton.BackColor = Color.LightGreen;
            }

            UpdateConnectionStatus();
        }

        private void UpdateConnectionStatus()
        {
            if (isMockMode)
            {
                statusLabel.Text = "Mock Mode Active - Simulating scale data";
                statusLabel.BackColor = Color.LightYellow;
            }
            else if (serialPort.IsOpen)
            {
                statusLabel.Text = $"Connected to {serialPort.PortName} at {serialPort.BaudRate} baud";
                statusLabel.BackColor = Color.LightGreen;
            }
            else
            {
                statusLabel.Text = "Ready to connect to RS232 scale";
                statusLabel.BackColor = Color.LightGray;
            }
        }

        private void InitializeMockTimer()
        {
            mockTimer = new System.Windows.Forms.Timer
            {
                Interval = 1000 // Update every second
            };
            mockTimer.Tick += MockTimer_Tick;
            mockTimer.Start();
        }

        private void MockTimer_Tick(object sender, EventArgs e)
        {
            if (isMockMode)
            {
                // Generate random weight between 0 and 50 kg
                double weight = Math.Round(random.NextDouble() * 50, 2);
                UpdateWeight(weight);
            }
        }


        private void InitializeSerialPort()
        {
            serialPort = new SerialPort
            {
                BaudRate = 9600,
                Parity = Parity.None,
                DataBits = 8,
                StopBits = StopBits.One,
                Handshake = Handshake.None
            };
            serialPort.DataReceived += SerialPort_DataReceived;
        }

        private void UpdateWeight(double weight)
        {
            currentWeightLabel.Text = $"{weight:F2} kg";

            // Record the weight with timestamp
            var record = new WeightRecord
            {
                Timestamp = DateTime.Now,
                Weight = weight
            };

            weightHistory.Add(record);

            // Update DataGridView
            historyDataGridView.Rows.Insert(0,
                record.Timestamp.ToString("yyyy-MM-dd HH:mm:ss.fff"),
                $"{record.Weight:F2}");

            // Keep only last 100 records
            if (weightHistory.Count > 100)
            {
                weightHistory.RemoveAt(0);
                if (historyDataGridView.Rows.Count > 100)
                    historyDataGridView.Rows.RemoveAt(historyDataGridView.Rows.Count - 1);
            }
        }

        private void SerialPort_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            if (!isMockMode && serialPort.IsOpen)
            {
                try
                {
                    string data = serialPort.ReadExisting();
                    // Parse the weight data (adjust parsing based on your scale's protocol)
                    if (double.TryParse(data, out double weight))
                    {
                        this.Invoke(new Action(() => UpdateWeight(weight)));
                    }
                }
                catch (Exception ex)
                {
                    this.Invoke(new Action(() =>
                        statusLabel.Text = $"Error reading data: {ex.Message}"));
                }
            }
        }

        private void ConnectButton_Click(object sender, EventArgs e)
        {
            if (isMockMode)
            {
                MessageBox.Show("In Mock Mode - Using simulated scale data.",
                    "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!serialPort.IsOpen)
            {
                try
                {
                    serialPort.PortName = comPortComboBox.SelectedItem?.ToString();
                    serialPort.BaudRate = (int)(baudRateComboBox.SelectedItem ?? 9600);
                    serialPort.Open();
                    connectButton.Text = "Disconnect";
                    connectButton.BackColor = Color.LightCoral;
                    statusLabel.Text = $"Connected to {serialPort.PortName} at {serialPort.BaudRate} baud";
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to connect: {ex.Message}",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                try
                {
                    serialPort.Close();
                    connectButton.Text = "Connect";
                    connectButton.BackColor = Color.LightGreen;
                    statusLabel.Text = "Disconnected";
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to disconnect: {ex.Message}",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
