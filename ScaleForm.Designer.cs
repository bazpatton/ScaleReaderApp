using System.Drawing;
using System.Windows.Forms;

namespace ScaleReaderApp
{
    partial class ScaleForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.mainPanel = new System.Windows.Forms.TableLayoutPanel();
            this.weightPanel = new System.Windows.Forms.Panel();
            this.currentWeightLabel = new System.Windows.Forms.Label();
            this.connectionPanel = new System.Windows.Forms.TableLayoutPanel();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.comPortComboBox = new System.Windows.Forms.ComboBox();
            this.baudRateComboBox = new System.Windows.Forms.ComboBox();
            this.connectButton = new System.Windows.Forms.Button();
            this.modePanel = new System.Windows.Forms.Panel();
            this.modeGroup = new System.Windows.Forms.GroupBox();
            this.radioButton2 = new System.Windows.Forms.RadioButton();
            this.mockModeRadio = new System.Windows.Forms.RadioButton();
            this.statusLabel = new System.Windows.Forms.Label();
            this.historyPanel = new System.Windows.Forms.Panel();
            this.historyDataGridView = new System.Windows.Forms.DataGridView();
            this.mainPanel.SuspendLayout();
            this.weightPanel.SuspendLayout();
            this.connectionPanel.SuspendLayout();
            this.modePanel.SuspendLayout();
            this.modeGroup.SuspendLayout();
            this.historyPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.historyDataGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // mainPanel
            // 
            this.mainPanel.ColumnCount = 2;
            this.mainPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.mainPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.mainPanel.Controls.Add(this.weightPanel, 0, 0);
            this.mainPanel.Controls.Add(this.connectionPanel, 1, 0);
            this.mainPanel.Controls.Add(this.modePanel, 0, 1);
            this.mainPanel.Controls.Add(this.statusLabel, 0, 2);
            this.mainPanel.Controls.Add(this.historyPanel, 0, 3);
            this.mainPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mainPanel.Location = new System.Drawing.Point(0, 0);
            this.mainPanel.Margin = new System.Windows.Forms.Padding(4);
            this.mainPanel.Name = "mainPanel";
            this.mainPanel.Padding = new System.Windows.Forms.Padding(14, 15, 14, 15);
            this.mainPanel.RowCount = 4;
            this.mainPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 225F));
            this.mainPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 120F));
            this.mainPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 60F));
            this.mainPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.mainPanel.Size = new System.Drawing.Size(1078, 842);
            this.mainPanel.TabIndex = 0;
            // 
            // weightPanel
            // 
            this.weightPanel.BackColor = System.Drawing.Color.LightBlue;
            this.weightPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.weightPanel.Controls.Add(this.currentWeightLabel);
            this.weightPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.weightPanel.Location = new System.Drawing.Point(18, 19);
            this.weightPanel.Margin = new System.Windows.Forms.Padding(4);
            this.weightPanel.Name = "weightPanel";
            this.weightPanel.Size = new System.Drawing.Size(517, 217);
            this.weightPanel.TabIndex = 0;
            // 
            // currentWeightLabel
            // 
            this.currentWeightLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.currentWeightLabel.Font = new System.Drawing.Font("Segoe UI", 32F, System.Drawing.FontStyle.Bold);
            this.currentWeightLabel.Location = new System.Drawing.Point(0, 0);
            this.currentWeightLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.currentWeightLabel.Name = "currentWeightLabel";
            this.currentWeightLabel.Size = new System.Drawing.Size(515, 215);
            this.currentWeightLabel.TabIndex = 0;
            this.currentWeightLabel.Text = "0.00 kg";
            this.currentWeightLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // connectionPanel
            // 
            this.connectionPanel.ColumnCount = 2;
            this.connectionPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.connectionPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.connectionPanel.Controls.Add(this.label1, 0, 0);
            this.connectionPanel.Controls.Add(this.label2, 0, 1);
            this.connectionPanel.Controls.Add(this.comPortComboBox, 1, 0);
            this.connectionPanel.Controls.Add(this.baudRateComboBox, 1, 1);
            this.connectionPanel.Controls.Add(this.connectButton, 0, 2);
            this.connectionPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.connectionPanel.Location = new System.Drawing.Point(543, 19);
            this.connectionPanel.Margin = new System.Windows.Forms.Padding(4);
            this.connectionPanel.Name = "connectionPanel";
            this.connectionPanel.Padding = new System.Windows.Forms.Padding(7, 8, 7, 8);
            this.connectionPanel.RowCount = 3;
            this.connectionPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.connectionPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.connectionPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.connectionPanel.Size = new System.Drawing.Size(517, 217);
            this.connectionPanel.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(11, 8);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(106, 25);
            this.label1.TabIndex = 0;
            this.label1.Text = "COM Port:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(11, 58);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(109, 25);
            this.label2.TabIndex = 1;
            this.label2.Text = "Baud Rate:";
            // 
            // comPortComboBox
            // 
            this.comPortComboBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.comPortComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comPortComboBox.FormattingEnabled = true;
            this.comPortComboBox.Location = new System.Drawing.Point(262, 12);
            this.comPortComboBox.Margin = new System.Windows.Forms.Padding(4);
            this.comPortComboBox.Name = "comPortComboBox";
            this.comPortComboBox.Size = new System.Drawing.Size(244, 32);
            this.comPortComboBox.TabIndex = 2;
            // 
            // baudRateComboBox
            // 
            this.baudRateComboBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.baudRateComboBox.FormattingEnabled = true;
            this.baudRateComboBox.Location = new System.Drawing.Point(262, 62);
            this.baudRateComboBox.Margin = new System.Windows.Forms.Padding(4);
            this.baudRateComboBox.Name = "baudRateComboBox";
            this.baudRateComboBox.Size = new System.Drawing.Size(244, 32);
            this.baudRateComboBox.TabIndex = 3;
            // 
            // connectButton
            // 
            this.connectButton.BackColor = System.Drawing.Color.LightGreen;
            this.connectionPanel.SetColumnSpan(this.connectButton, 2);
            this.connectButton.Dock = System.Windows.Forms.DockStyle.Fill;
            this.connectButton.Location = new System.Drawing.Point(11, 112);
            this.connectButton.Margin = new System.Windows.Forms.Padding(4);
            this.connectButton.Name = "connectButton";
            this.connectButton.Size = new System.Drawing.Size(495, 93);
            this.connectButton.TabIndex = 4;
            this.connectButton.Text = "Connect";
            this.connectButton.UseVisualStyleBackColor = false;
            this.connectButton.Click += new System.EventHandler(this.ConnectButton_Click);
            // 
            // modePanel
            // 
            this.mainPanel.SetColumnSpan(this.modePanel, 2);
            this.modePanel.Controls.Add(this.modeGroup);
            this.modePanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.modePanel.Location = new System.Drawing.Point(18, 244);
            this.modePanel.Margin = new System.Windows.Forms.Padding(4);
            this.modePanel.Name = "modePanel";
            this.modePanel.Padding = new System.Windows.Forms.Padding(14, 15, 14, 15);
            this.modePanel.Size = new System.Drawing.Size(1042, 112);
            this.modePanel.TabIndex = 2;
            // 
            // modeGroup
            // 
            this.modeGroup.Controls.Add(this.radioButton2);
            this.modeGroup.Controls.Add(this.mockModeRadio);
            this.modeGroup.Dock = System.Windows.Forms.DockStyle.Fill;
            this.modeGroup.Location = new System.Drawing.Point(14, 15);
            this.modeGroup.Margin = new System.Windows.Forms.Padding(4);
            this.modeGroup.Name = "modeGroup";
            this.modeGroup.Padding = new System.Windows.Forms.Padding(4);
            this.modeGroup.Size = new System.Drawing.Size(1014, 82);
            this.modeGroup.TabIndex = 0;
            this.modeGroup.TabStop = false;
            this.modeGroup.Text = "Operation Mode";
            // 
            // radioButton2
            // 
            this.radioButton2.AutoSize = true;
            this.radioButton2.Location = new System.Drawing.Point(314, 33);
            this.radioButton2.Margin = new System.Windows.Forms.Padding(4);
            this.radioButton2.Name = "radioButton2";
            this.radioButton2.Size = new System.Drawing.Size(210, 29);
            this.radioButton2.TabIndex = 1;
            this.radioButton2.TabStop = true;
            this.radioButton2.Text = "Real Mode (RS232)";
            this.radioButton2.UseVisualStyleBackColor = true;
            this.radioButton2.CheckedChanged += new System.EventHandler(this.ModeRadio_CheckedChanged);
            // 
            // mockModeRadio
            // 
            this.mockModeRadio.AutoSize = true;
            this.mockModeRadio.Checked = true;
            this.mockModeRadio.Location = new System.Drawing.Point(10, 33);
            this.mockModeRadio.Margin = new System.Windows.Forms.Padding(4);
            this.mockModeRadio.Name = "mockModeRadio";
            this.mockModeRadio.Size = new System.Drawing.Size(301, 29);
            this.mockModeRadio.TabIndex = 0;
            this.mockModeRadio.TabStop = true;
            this.mockModeRadio.Text = "Mock Mode (Simulated Scale)";
            this.mockModeRadio.UseVisualStyleBackColor = true;
            this.mockModeRadio.CheckedChanged += new System.EventHandler(this.ModeRadio_CheckedChanged);
            // 
            // statusLabel
            // 
            this.statusLabel.AutoSize = true;
            this.statusLabel.BackColor = System.Drawing.Color.LightGray;
            this.statusLabel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.mainPanel.SetColumnSpan(this.statusLabel, 2);
            this.statusLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.statusLabel.Location = new System.Drawing.Point(18, 360);
            this.statusLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.statusLabel.Name = "statusLabel";
            this.statusLabel.Size = new System.Drawing.Size(1042, 60);
            this.statusLabel.TabIndex = 3;
            this.statusLabel.Text = "Ready";
            this.statusLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // historyPanel
            // 
            this.mainPanel.SetColumnSpan(this.historyPanel, 2);
            this.historyPanel.Controls.Add(this.historyDataGridView);
            this.historyPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.historyPanel.Location = new System.Drawing.Point(18, 424);
            this.historyPanel.Margin = new System.Windows.Forms.Padding(4);
            this.historyPanel.Name = "historyPanel";
            this.historyPanel.Size = new System.Drawing.Size(1042, 399);
            this.historyPanel.TabIndex = 4;
            // 
            // historyDataGridView
            // 
            this.historyDataGridView.AllowUserToDeleteRows = false;
            this.historyDataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.historyDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.historyDataGridView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.historyDataGridView.Location = new System.Drawing.Point(0, 0);
            this.historyDataGridView.Margin = new System.Windows.Forms.Padding(4);
            this.historyDataGridView.Name = "historyDataGridView";
            this.historyDataGridView.ReadOnly = true;
            this.historyDataGridView.RowHeadersWidth = 72;
            this.historyDataGridView.RowTemplate.Height = 24;
            this.historyDataGridView.Size = new System.Drawing.Size(1042, 399);
            this.historyDataGridView.TabIndex = 0;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 24F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1078, 842);
            this.Controls.Add(this.mainPanel);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Scales";
            this.mainPanel.ResumeLayout(false);
            this.mainPanel.PerformLayout();
            this.weightPanel.ResumeLayout(false);
            this.connectionPanel.ResumeLayout(false);
            this.connectionPanel.PerformLayout();
            this.modePanel.ResumeLayout(false);
            this.modeGroup.ResumeLayout(false);
            this.modeGroup.PerformLayout();
            this.historyPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.historyDataGridView)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel mainPanel;

        private Panel weightPanel;
        private Label currentWeightLabel;
        private TableLayoutPanel connectionPanel;
        private Label label1;
        private Label label2;
        private ComboBox comPortComboBox;
        private ComboBox baudRateComboBox;
        private Button connectButton;
        private Panel modePanel;
        private GroupBox modeGroup;
        private RadioButton mockModeRadio;
        private RadioButton radioButton2;
        private Label statusLabel;
        private Panel historyPanel;
        private DataGridView historyDataGridView;
    }
}

