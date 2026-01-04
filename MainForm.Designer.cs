using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO.Ports;
using System.Windows.Forms;

namespace ScaleReaderApp
{
    public partial class MainForm : Form
    {
        private SerialPort serialPort;
        private bool isMockMode = true;
        private Random random = new Random();
        private System.Windows.Forms.Timer mockTimer;
        private List<WeightRecord> weightHistory = new List<WeightRecord>();

        //public MainForm()
        //{
        //    InitializeComponent();

        //}

        private void InitializeComponent()
        {


            // Form setup
            this.Text = "Scale Reader";
            this.Size = new Size(800, 600);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Main layout panel
            var mainPanel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 4,
                Padding = new Padding(10),
                ColumnStyles =
                {
                    new ColumnStyle(SizeType.Percent, 50F),
                    new ColumnStyle(SizeType.Percent, 50F)
                },
                RowStyles =
                {
                    new RowStyle(SizeType.Absolute, 150F),
                    new RowStyle(SizeType.Absolute, 40F),
                    new RowStyle(SizeType.Absolute, 40F),
                    new RowStyle(SizeType.Percent, 100F)
                }
            };

            // Current weight display
            var weightPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.LightBlue
            };

            currentWeightLabel = new Label
            {
                Text = "0.00 kg",
                Font = new Font("Segoe UI", 48, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Fill
            };
            weightPanel.Controls.Add(currentWeightLabel);

            // Connection controls panel
            var connectionPanel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 3,
                Padding = new Padding(5)
            };

            // Port selection
            connectionPanel.Controls.Add(new Label { Text = "COM Port:", AutoSize = true }, 0, 0);
            comPortComboBox = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList };
            connectionPanel.Controls.Add(comPortComboBox, 1, 0);

            // Baud rate selection
            connectionPanel.Controls.Add(new Label { Text = "Baud Rate:", AutoSize = true }, 0, 1);
            baudRateComboBox = new ComboBox { Dock = DockStyle.Fill };
            connectionPanel.Controls.Add(baudRateComboBox, 1, 1);

            // Connection button
            connectButton = new Button
            {
                Text = "Connect",
                Dock = DockStyle.Fill,
                BackColor = Color.LightGreen
            };
            connectButton.Click += ConnectButton_Click;
            connectionPanel.Controls.Add(connectButton, 0, 2);
            connectionPanel.SetColumnSpan(connectButton, 2);

            // Mode selection
            modePanel = new Panel { Dock = DockStyle.Fill };
            var modeGroup = new GroupBox
            {
                Text = "Operation Mode",
                Dock = DockStyle.Fill,
                Padding = new Padding(10)
            };

            mockModeRadio = new RadioButton
            {
                Text = "Mock Mode (Simulated Scale)",
                Checked = true,
                Location = new Point(10, 20),
                AutoSize = true
            };
            mockModeRadio.CheckedChanged += ModeRadio_CheckedChanged;

            realModeRadio = new RadioButton
            {
                Text = "Real Mode (RS232)",
                Location = new Point(10, 50),
                AutoSize = true
            };
            realModeRadio.CheckedChanged += ModeRadio_CheckedChanged;

            modeGroup.Controls.Add(mockModeRadio);
            modeGroup.Controls.Add(realModeRadio);
            modePanel.Controls.Add(modeGroup);

            // Status label
            statusLabel = new Label
            {
                Text = "Ready",
                TextAlign = ContentAlignment.MiddleLeft,
                Dock = DockStyle.Fill,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.LightGray
            };

            // History DataGridView
            historyDataGridView = new DataGridView
            {
                Dock = DockStyle.Fill,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            var historyPanel = new Panel { Dock = DockStyle.Fill };
            historyPanel.Controls.Add(new Label { Text = "Weight History", Dock = DockStyle.Top });
            historyPanel.Controls.Add(historyDataGridView);

            // Add controls to main panel
            mainPanel.Controls.Add(weightPanel, 0, 0);
            mainPanel.Controls.Add(connectionPanel, 1, 0);
            mainPanel.Controls.Add(modePanel, 0, 1);
            mainPanel.SetColumnSpan(modePanel, 2);
            mainPanel.Controls.Add(statusLabel, 0, 2);
            mainPanel.SetColumnSpan(statusLabel, 2);
            mainPanel.Controls.Add(historyPanel, 0, 3);
            mainPanel.SetColumnSpan(historyPanel, 2);

            this.Controls.Add(mainPanel);
            SetupDataGridView();
            LoadAvailablePorts();
            LoadBaudRates();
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

        // Form controls
        private Label currentWeightLabel;
        private ComboBox comPortComboBox;
        private ComboBox baudRateComboBox;
        private Button connectButton;
        private Label statusLabel;
        private DataGridView historyDataGridView;
        private Panel modePanel;
        private RadioButton mockModeRadio;
        private RadioButton realModeRadio;

        // Weight record class
        private class WeightRecord
        {
            public DateTime Timestamp { get; set; }
            public double Weight { get; set; }
        }
    }
}