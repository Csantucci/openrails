// #define INCLUDE_TIMETABLE_INPUT

namespace Menu
{
    partial class MainForm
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
            components = new System.ComponentModel.Container();
            var resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            checkBoxWindowed = new System.Windows.Forms.CheckBox();
            buttonStart = new System.Windows.Forms.Button();
            labelLogo = new System.Windows.Forms.Label();
            folderBrowserDialog = new System.Windows.Forms.FolderBrowserDialog();
            checkBoxWarnings = new System.Windows.Forms.CheckBox();
            buttonOptions = new System.Windows.Forms.Button();
            buttonResume = new System.Windows.Forms.Button();
            buttonTools = new System.Windows.Forms.Button();
            comboBoxFolder = new System.Windows.Forms.ComboBox();
            comboBoxRoute = new System.Windows.Forms.ComboBox();
            label2 = new System.Windows.Forms.Label();
            textBoxMPHost = new System.Windows.Forms.TextBox();
            label14 = new System.Windows.Forms.Label();
            label13 = new System.Windows.Forms.Label();
            textBoxMPUser = new System.Windows.Forms.TextBox();
            groupBox1 = new System.Windows.Forms.GroupBox();
            radioButtonMPServer = new System.Windows.Forms.RadioButton();
            radioButtonMPClient = new System.Windows.Forms.RadioButton();
            buttonStartMP = new System.Windows.Forms.Button();
            buttonResumeMP = new System.Windows.Forms.Button();
            groupBox3 = new System.Windows.Forms.GroupBox();
            label1 = new System.Windows.Forms.Label();
            panelDetails = new System.Windows.Forms.Panel();
            panel1 = new System.Windows.Forms.Panel();
            buttonDocuments = new System.Windows.Forms.Button();
            buttonDownloadContent = new System.Windows.Forms.Button();
            label25 = new System.Windows.Forms.Label();
            radioButtonModeActivity = new System.Windows.Forms.RadioButton();
            radioButtonModeTimetable = new System.Windows.Forms.RadioButton();
            panelModeActivity = new System.Windows.Forms.Panel();
            checkDebriefActivityEval = new System.Windows.Forms.CheckBox();
            label3 = new System.Windows.Forms.Label();
            comboBoxActivity = new System.Windows.Forms.ComboBox();
            label4 = new System.Windows.Forms.Label();
            comboBoxLocomotive = new System.Windows.Forms.ComboBox();
            comboBoxConsist = new System.Windows.Forms.ComboBox();
            label5 = new System.Windows.Forms.Label();
            label6 = new System.Windows.Forms.Label();
            comboBoxStartAt = new System.Windows.Forms.ComboBox();
            label7 = new System.Windows.Forms.Label();
            comboBoxHeadTo = new System.Windows.Forms.ComboBox();
            label11 = new System.Windows.Forms.Label();
            label9 = new System.Windows.Forms.Label();
            comboBoxStartTime = new System.Windows.Forms.ComboBox();
            comboBoxDuration = new System.Windows.Forms.ComboBox();
            comboBoxStartWeather = new System.Windows.Forms.ComboBox();
            label12 = new System.Windows.Forms.Label();
            comboBoxStartSeason = new System.Windows.Forms.ComboBox();
            label10 = new System.Windows.Forms.Label();
            comboBoxDifficulty = new System.Windows.Forms.ComboBox();
            label8 = new System.Windows.Forms.Label();
            panelModeTimetable = new System.Windows.Forms.Panel();
            checkBoxTTWatchMode = new System.Windows.Forms.CheckBox();
            labelTimetableWeatherFile = new System.Windows.Forms.Label();
            comboBoxTimetableWeatherFile = new System.Windows.Forms.ComboBox();
            comboBoxTimetableDay = new System.Windows.Forms.ComboBox();
            label22 = new System.Windows.Forms.Label();
            comboBoxTimetableWeather = new System.Windows.Forms.ComboBox();
            label20 = new System.Windows.Forms.Label();
            comboBoxTimetableSeason = new System.Windows.Forms.ComboBox();
            label21 = new System.Windows.Forms.Label();
            labelTTStartLocation = new System.Windows.Forms.Label();
            comboBoxTTStartLocation = new System.Windows.Forms.ComboBox();
            labelTTStartTime = new System.Windows.Forms.Label();
            comboBoxTTStartTime = new System.Windows.Forms.ComboBox();
            label24 = new System.Windows.Forms.Label();
            comboBoxTimetableTrain = new System.Windows.Forms.ComboBox();
            label23 = new System.Windows.Forms.Label();
            comboBoxTimetable = new System.Windows.Forms.ComboBox();
            comboBoxTimetableSet = new System.Windows.Forms.ComboBox();
            label15 = new System.Windows.Forms.Label();
            testingToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            contextMenuStripTools = new System.Windows.Forms.ContextMenuStrip(components);
            contextMenuStripDocuments = new System.Windows.Forms.ContextMenuStrip(components);
            lblNotificationCount = new System.Windows.Forms.Label();
            pbNotificationsSome = new System.Windows.Forms.PictureBox();
            pbNotificationsNone = new System.Windows.Forms.PictureBox();
            pictureBoxLogo = new System.Windows.Forms.PictureBox();
            ttNotifications = new System.Windows.Forms.ToolTip(components);
            groupBox1.SuspendLayout();
            groupBox3.SuspendLayout();
            panel1.SuspendLayout();
            panelModeActivity.SuspendLayout();
            panelModeTimetable.SuspendLayout();
            contextMenuStripTools.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pbNotificationsSome).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbNotificationsNone).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxLogo).BeginInit();
            SuspendLayout();
            // 
            // checkBoxWindowed
            // 
            checkBoxWindowed.AutoSize = true;
            checkBoxWindowed.Checked = true;
            checkBoxWindowed.CheckState = System.Windows.Forms.CheckState.Checked;
            checkBoxWindowed.Location = new System.Drawing.Point(127, 82);
            checkBoxWindowed.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            checkBoxWindowed.Name = "checkBoxWindowed";
            checkBoxWindowed.Size = new System.Drawing.Size(83, 19);
            checkBoxWindowed.TabIndex = 2;
            checkBoxWindowed.Text = "Windowed";
            checkBoxWindowed.UseVisualStyleBackColor = true;
            // 
            // buttonStart
            // 
            buttonStart.Enabled = false;
            buttonStart.Location = new System.Drawing.Point(7, 22);
            buttonStart.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            buttonStart.Name = "buttonStart";
            buttonStart.Size = new System.Drawing.Size(88, 53);
            buttonStart.TabIndex = 0;
            buttonStart.Text = "Start";
            buttonStart.Click += buttonStart_Click;
            // 
            // labelLogo
            // 
            labelLogo.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            labelLogo.Font = new System.Drawing.Font("Arial", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            labelLogo.ForeColor = System.Drawing.Color.Gray;
            labelLogo.Location = new System.Drawing.Point(112, 545);
            labelLogo.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            labelLogo.Name = "labelLogo";
            labelLogo.Size = new System.Drawing.Size(261, 74);
            labelLogo.TabIndex = 11;
            labelLogo.Text = "Open Rails NYMG";
            labelLogo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            labelLogo.UseMnemonic = false;
            // 
            // folderBrowserDialog
            // 
            folderBrowserDialog.Description = "Navigate to your alternate MSTS installation folder.";
            folderBrowserDialog.ShowNewFolderButton = false;
            // 
            // checkBoxWarnings
            // 
            checkBoxWarnings.AutoSize = true;
            checkBoxWarnings.Checked = true;
            checkBoxWarnings.CheckState = System.Windows.Forms.CheckState.Checked;
            checkBoxWarnings.Location = new System.Drawing.Point(127, 55);
            checkBoxWarnings.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            checkBoxWarnings.Name = "checkBoxWarnings";
            checkBoxWarnings.Size = new System.Drawing.Size(70, 19);
            checkBoxWarnings.TabIndex = 4;
            checkBoxWarnings.Text = "Logging";
            checkBoxWarnings.UseVisualStyleBackColor = true;
            // 
            // buttonOptions
            // 
            buttonOptions.Location = new System.Drawing.Point(127, 22);
            buttonOptions.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            buttonOptions.Name = "buttonOptions";
            buttonOptions.Size = new System.Drawing.Size(88, 27);
            buttonOptions.TabIndex = 3;
            buttonOptions.Text = "Options";
            buttonOptions.Click += buttonOptions_Click;
            // 
            // buttonResume
            // 
            buttonResume.Enabled = false;
            buttonResume.Location = new System.Drawing.Point(8, 91);
            buttonResume.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            buttonResume.Name = "buttonResume";
            buttonResume.Size = new System.Drawing.Size(88, 47);
            buttonResume.TabIndex = 1;
            buttonResume.Text = "Resume/ Replay...";
            buttonResume.Click += buttonResume_Click;
            // 
            // buttonTools
            // 
            buttonTools.Location = new System.Drawing.Point(4, 55);
            buttonTools.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            buttonTools.Name = "buttonTools";
            buttonTools.Size = new System.Drawing.Size(117, 27);
            buttonTools.TabIndex = 1;
            buttonTools.Text = "Tools ▼";
            buttonTools.Click += buttonTools_Click;
            // 
            // comboBoxFolder
            // 
            comboBoxFolder.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest;
            comboBoxFolder.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            comboBoxFolder.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            comboBoxFolder.FormattingEnabled = true;
            comboBoxFolder.Location = new System.Drawing.Point(14, 36);
            comboBoxFolder.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            comboBoxFolder.Name = "comboBoxFolder";
            comboBoxFolder.Size = new System.Drawing.Size(327, 23);
            comboBoxFolder.TabIndex = 1;
            comboBoxFolder.SelectedIndexChanged += comboBoxFolder_SelectedIndexChanged;
            // 
            // comboBoxRoute
            // 
            comboBoxRoute.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest;
            comboBoxRoute.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            comboBoxRoute.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            comboBoxRoute.FormattingEnabled = true;
            comboBoxRoute.Location = new System.Drawing.Point(14, 89);
            comboBoxRoute.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            comboBoxRoute.Name = "comboBoxRoute";
            comboBoxRoute.Size = new System.Drawing.Size(327, 23);
            comboBoxRoute.TabIndex = 3;
            comboBoxRoute.SelectedIndexChanged += comboBoxRoute_SelectedIndexChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new System.Drawing.Point(14, 67);
            label2.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            label2.Name = "label2";
            label2.Size = new System.Drawing.Size(41, 15);
            label2.TabIndex = 2;
            label2.Text = "Route:";
            label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // textBoxMPHost
            // 
            textBoxMPHost.Location = new System.Drawing.Point(97, 52);
            textBoxMPHost.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            textBoxMPHost.Name = "textBoxMPHost";
            textBoxMPHost.Size = new System.Drawing.Size(181, 23);
            textBoxMPHost.TabIndex = 3;
            textBoxMPHost.TextChanged += textBoxMPUser_TextChanged;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Location = new System.Drawing.Point(7, 55);
            label14.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            label14.Name = "label14";
            label14.Size = new System.Drawing.Size(62, 15);
            label14.TabIndex = 2;
            label14.Text = "Host/port:";
            label14.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new System.Drawing.Point(7, 25);
            label13.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            label13.Name = "label13";
            label13.Size = new System.Drawing.Size(66, 15);
            label13.TabIndex = 0;
            label13.Text = "User name:";
            label13.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // textBoxMPUser
            // 
            textBoxMPUser.Location = new System.Drawing.Point(97, 22);
            textBoxMPUser.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            textBoxMPUser.Name = "textBoxMPUser";
            textBoxMPUser.Size = new System.Drawing.Size(181, 23);
            textBoxMPUser.TabIndex = 1;
            textBoxMPUser.TextChanged += textBoxMPUser_TextChanged;
            // 
            // groupBox1
            // 
            groupBox1.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            groupBox1.Controls.Add(radioButtonMPServer);
            groupBox1.Controls.Add(radioButtonMPClient);
            groupBox1.Controls.Add(buttonStartMP);
            groupBox1.Controls.Add(buttonResumeMP);
            groupBox1.Controls.Add(label13);
            groupBox1.Controls.Add(textBoxMPHost);
            groupBox1.Controls.Add(textBoxMPUser);
            groupBox1.Controls.Add(label14);
            groupBox1.Location = new System.Drawing.Point(696, 480);
            groupBox1.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new System.Windows.Forms.Padding(4, 3, 4, 3);
            groupBox1.Size = new System.Drawing.Size(286, 138);
            groupBox1.TabIndex = 15;
            groupBox1.TabStop = false;
            groupBox1.Text = "Multiplayer";
            // 
            // radioButtonMPServer
            // 
            radioButtonMPServer.Location = new System.Drawing.Point(10, 105);
            radioButtonMPServer.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            radioButtonMPServer.Name = "radioButtonMPServer";
            radioButtonMPServer.Size = new System.Drawing.Size(88, 23);
            radioButtonMPServer.TabIndex = 9;
            radioButtonMPServer.Text = "Server";
            radioButtonMPServer.UseVisualStyleBackColor = true;
            radioButtonMPServer.CheckedChanged += radioButtonMode_CheckedChanged;
            // 
            // radioButtonMPClient
            // 
            radioButtonMPClient.Checked = true;
            radioButtonMPClient.Location = new System.Drawing.Point(10, 77);
            radioButtonMPClient.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            radioButtonMPClient.Name = "radioButtonMPClient";
            radioButtonMPClient.Size = new System.Drawing.Size(88, 23);
            radioButtonMPClient.TabIndex = 8;
            radioButtonMPClient.TabStop = true;
            radioButtonMPClient.Text = "Client";
            radioButtonMPClient.UseVisualStyleBackColor = true;
            radioButtonMPClient.CheckedChanged += radioButtonMode_CheckedChanged;
            // 
            // buttonStartMP
            // 
            buttonStartMP.Enabled = false;
            buttonStartMP.Location = new System.Drawing.Point(97, 102);
            buttonStartMP.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            buttonStartMP.Name = "buttonStartMP";
            buttonStartMP.Size = new System.Drawing.Size(88, 27);
            buttonStartMP.TabIndex = 7;
            buttonStartMP.Text = "Start MP";
            buttonStartMP.Click += buttonStartMP_Click;
            // 
            // buttonResumeMP
            // 
            buttonResumeMP.Enabled = false;
            buttonResumeMP.Location = new System.Drawing.Point(191, 102);
            buttonResumeMP.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            buttonResumeMP.Name = "buttonResumeMP";
            buttonResumeMP.Size = new System.Drawing.Size(88, 27);
            buttonResumeMP.TabIndex = 6;
            buttonResumeMP.Text = "Resume MP";
            buttonResumeMP.Click += buttonResumeMP_Click;
            // 
            // groupBox3
            // 
            groupBox3.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            groupBox3.Controls.Add(buttonResume);
            groupBox3.Controls.Add(buttonStart);
            groupBox3.Location = new System.Drawing.Point(588, 480);
            groupBox3.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            groupBox3.Name = "groupBox3";
            groupBox3.Padding = new System.Windows.Forms.Padding(4, 3, 4, 3);
            groupBox3.Size = new System.Drawing.Size(102, 138);
            groupBox3.TabIndex = 14;
            groupBox3.TabStop = false;
            groupBox3.Text = "Singleplayer";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new System.Drawing.Point(14, 14);
            label1.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            label1.Name = "label1";
            label1.Size = new System.Drawing.Size(105, 15);
            label1.TabIndex = 0;
            label1.Text = "Installation profile:";
            label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panelDetails
            // 
            panelDetails.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            panelDetails.AutoScroll = true;
            panelDetails.BackColor = System.Drawing.SystemColors.Window;
            panelDetails.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            panelDetails.ForeColor = System.Drawing.SystemColors.WindowText;
            panelDetails.Location = new System.Drawing.Point(349, 36);
            panelDetails.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            panelDetails.Name = "panelDetails";
            panelDetails.Size = new System.Drawing.Size(633, 437);
            panelDetails.TabIndex = 20;
            // 
            // panel1
            // 
            panel1.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            panel1.Controls.Add(buttonDocuments);
            panel1.Controls.Add(buttonDownloadContent);
            panel1.Controls.Add(buttonOptions);
            panel1.Controls.Add(checkBoxWarnings);
            panel1.Controls.Add(checkBoxWindowed);
            panel1.Controls.Add(buttonTools);
            panel1.Location = new System.Drawing.Point(363, 480);
            panel1.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            panel1.Name = "panel1";
            panel1.Size = new System.Drawing.Size(218, 138);
            panel1.TabIndex = 13;
            // 
            // buttonDocuments
            // 
            buttonDocuments.Location = new System.Drawing.Point(4, 91);
            buttonDocuments.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            buttonDocuments.Name = "buttonDocuments";
            buttonDocuments.Size = new System.Drawing.Size(117, 27);
            buttonDocuments.TabIndex = 2;
            buttonDocuments.Text = "Documents ▼";
            buttonDocuments.UseVisualStyleBackColor = true;
            buttonDocuments.Click += buttonDocuments_Click;
            // 
            // buttonDownloadContent
            // 
            buttonDownloadContent.Location = new System.Drawing.Point(4, 22);
            buttonDownloadContent.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            buttonDownloadContent.Name = "buttonDownloadContent";
            buttonDownloadContent.Size = new System.Drawing.Size(117, 27);
            buttonDownloadContent.TabIndex = 0;
            buttonDownloadContent.Text = "Content";
            buttonDownloadContent.Click += buttonDownloadContent_Click;
            // 
            // label25
            // 
            label25.AutoSize = true;
            label25.Location = new System.Drawing.Point(14, 120);
            label25.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            label25.Name = "label25";
            label25.Size = new System.Drawing.Size(41, 15);
            label25.TabIndex = 4;
            label25.Text = "Mode:";
            label25.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // radioButtonModeActivity
            // 
            radioButtonModeActivity.Checked = true;
            radioButtonModeActivity.Location = new System.Drawing.Point(14, 143);
            radioButtonModeActivity.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            radioButtonModeActivity.Name = "radioButtonModeActivity";
            radioButtonModeActivity.Size = new System.Drawing.Size(152, 23);
            radioButtonModeActivity.TabIndex = 6;
            radioButtonModeActivity.TabStop = true;
            radioButtonModeActivity.Text = "Activity";
            radioButtonModeActivity.UseVisualStyleBackColor = true;
            radioButtonModeActivity.CheckedChanged += radioButtonMode_CheckedChanged;
            // 
            // radioButtonModeTimetable
            // 
            radioButtonModeTimetable.Location = new System.Drawing.Point(190, 142);
            radioButtonModeTimetable.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            radioButtonModeTimetable.Name = "radioButtonModeTimetable";
            radioButtonModeTimetable.Size = new System.Drawing.Size(152, 23);
            radioButtonModeTimetable.TabIndex = 7;
            radioButtonModeTimetable.Text = "Timetable";
            radioButtonModeTimetable.UseVisualStyleBackColor = true;
            radioButtonModeTimetable.CheckedChanged += radioButtonMode_CheckedChanged;
            // 
            // panelModeActivity
            // 
            panelModeActivity.Controls.Add(checkDebriefActivityEval);
            panelModeActivity.Controls.Add(label3);
            panelModeActivity.Controls.Add(comboBoxActivity);
            panelModeActivity.Controls.Add(label4);
            panelModeActivity.Controls.Add(comboBoxLocomotive);
            panelModeActivity.Controls.Add(comboBoxConsist);
            panelModeActivity.Controls.Add(label5);
            panelModeActivity.Controls.Add(label6);
            panelModeActivity.Controls.Add(comboBoxStartAt);
            panelModeActivity.Controls.Add(label7);
            panelModeActivity.Controls.Add(comboBoxHeadTo);
            panelModeActivity.Controls.Add(label11);
            panelModeActivity.Controls.Add(label9);
            panelModeActivity.Controls.Add(comboBoxStartTime);
            panelModeActivity.Controls.Add(comboBoxDuration);
            panelModeActivity.Controls.Add(comboBoxStartWeather);
            panelModeActivity.Controls.Add(label12);
            panelModeActivity.Controls.Add(comboBoxStartSeason);
            panelModeActivity.Controls.Add(label10);
            panelModeActivity.Controls.Add(comboBoxDifficulty);
            panelModeActivity.Controls.Add(label8);
            panelModeActivity.Location = new System.Drawing.Point(10, 168);
            panelModeActivity.Margin = new System.Windows.Forms.Padding(0);
            panelModeActivity.Name = "panelModeActivity";
            panelModeActivity.Size = new System.Drawing.Size(335, 359);
            panelModeActivity.TabIndex = 9;
            // 
            // checkDebriefActivityEval
            // 
            checkDebriefActivityEval.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
            checkDebriefActivityEval.Location = new System.Drawing.Point(156, 3);
            checkDebriefActivityEval.Margin = new System.Windows.Forms.Padding(2);
            checkDebriefActivityEval.Name = "checkDebriefActivityEval";
            checkDebriefActivityEval.Size = new System.Drawing.Size(174, 20);
            checkDebriefActivityEval.TabIndex = 20;
            checkDebriefActivityEval.Text = "Activity evaluation:";
            checkDebriefActivityEval.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            checkDebriefActivityEval.UseVisualStyleBackColor = true;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new System.Drawing.Point(4, 3);
            label3.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            label3.Name = "label3";
            label3.Size = new System.Drawing.Size(50, 15);
            label3.TabIndex = 0;
            label3.Text = "Activity:";
            label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // comboBoxActivity
            // 
            comboBoxActivity.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest;
            comboBoxActivity.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            comboBoxActivity.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            comboBoxActivity.FormattingEnabled = true;
            comboBoxActivity.Location = new System.Drawing.Point(4, 25);
            comboBoxActivity.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            comboBoxActivity.Name = "comboBoxActivity";
            comboBoxActivity.Size = new System.Drawing.Size(327, 23);
            comboBoxActivity.TabIndex = 1;
            comboBoxActivity.SelectedIndexChanged += comboBoxActivity_SelectedIndexChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new System.Drawing.Point(4, 57);
            label4.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            label4.Name = "label4";
            label4.Size = new System.Drawing.Size(73, 15);
            label4.TabIndex = 2;
            label4.Text = "Locomotive:";
            label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // comboBoxLocomotive
            // 
            comboBoxLocomotive.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest;
            comboBoxLocomotive.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            comboBoxLocomotive.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            comboBoxLocomotive.Enabled = false;
            comboBoxLocomotive.FormattingEnabled = true;
            comboBoxLocomotive.Location = new System.Drawing.Point(4, 78);
            comboBoxLocomotive.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            comboBoxLocomotive.Name = "comboBoxLocomotive";
            comboBoxLocomotive.Size = new System.Drawing.Size(327, 23);
            comboBoxLocomotive.TabIndex = 3;
            comboBoxLocomotive.SelectedIndexChanged += comboBoxLocomotive_SelectedIndexChanged;
            // 
            // comboBoxConsist
            // 
            comboBoxConsist.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest;
            comboBoxConsist.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            comboBoxConsist.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            comboBoxConsist.Enabled = false;
            comboBoxConsist.FormattingEnabled = true;
            comboBoxConsist.Location = new System.Drawing.Point(4, 129);
            comboBoxConsist.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            comboBoxConsist.Name = "comboBoxConsist";
            comboBoxConsist.Size = new System.Drawing.Size(327, 23);
            comboBoxConsist.TabIndex = 5;
            comboBoxConsist.SelectedIndexChanged += comboBoxConsist_SelectedIndexChanged;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new System.Drawing.Point(4, 107);
            label5.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            label5.Name = "label5";
            label5.Size = new System.Drawing.Size(49, 15);
            label5.TabIndex = 4;
            label5.Text = "Consist:";
            label5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new System.Drawing.Point(4, 160);
            label6.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            label6.Name = "label6";
            label6.Size = new System.Drawing.Size(64, 15);
            label6.TabIndex = 6;
            label6.Text = "Starting at:";
            label6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // comboBoxStartAt
            // 
            comboBoxStartAt.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest;
            comboBoxStartAt.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            comboBoxStartAt.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            comboBoxStartAt.Enabled = false;
            comboBoxStartAt.FormattingEnabled = true;
            comboBoxStartAt.Location = new System.Drawing.Point(4, 182);
            comboBoxStartAt.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            comboBoxStartAt.Name = "comboBoxStartAt";
            comboBoxStartAt.Size = new System.Drawing.Size(327, 23);
            comboBoxStartAt.TabIndex = 7;
            comboBoxStartAt.SelectedIndexChanged += comboBoxStartAt_SelectedIndexChanged;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new System.Drawing.Point(4, 213);
            label7.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            label7.Name = "label7";
            label7.Size = new System.Drawing.Size(69, 15);
            label7.TabIndex = 8;
            label7.Text = "Heading to:";
            label7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // comboBoxHeadTo
            // 
            comboBoxHeadTo.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest;
            comboBoxHeadTo.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            comboBoxHeadTo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            comboBoxHeadTo.Enabled = false;
            comboBoxHeadTo.FormattingEnabled = true;
            comboBoxHeadTo.Location = new System.Drawing.Point(4, 235);
            comboBoxHeadTo.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            comboBoxHeadTo.Name = "comboBoxHeadTo";
            comboBoxHeadTo.Size = new System.Drawing.Size(327, 23);
            comboBoxHeadTo.TabIndex = 9;
            comboBoxHeadTo.SelectedIndexChanged += comboBoxHeadTo_SelectedIndexChanged;
            // 
            // label11
            // 
            label11.Location = new System.Drawing.Point(167, 270);
            label11.Margin = new System.Windows.Forms.Padding(2);
            label11.Name = "label11";
            label11.Size = new System.Drawing.Size(78, 16);
            label11.TabIndex = 16;
            label11.Text = "Duration:";
            label11.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label9
            // 
            label9.Location = new System.Drawing.Point(5, 270);
            label9.Margin = new System.Windows.Forms.Padding(2);
            label9.Name = "label9";
            label9.Size = new System.Drawing.Size(65, 16);
            label9.TabIndex = 10;
            label9.Text = "Time:";
            label9.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // comboBoxStartTime
            // 
            comboBoxStartTime.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            comboBoxStartTime.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            comboBoxStartTime.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            comboBoxStartTime.Enabled = false;
            comboBoxStartTime.FormattingEnabled = true;
            comboBoxStartTime.Location = new System.Drawing.Point(71, 267);
            comboBoxStartTime.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            comboBoxStartTime.Name = "comboBoxStartTime";
            comboBoxStartTime.Size = new System.Drawing.Size(84, 23);
            comboBoxStartTime.TabIndex = 11;
            comboBoxStartTime.TextChanged += comboBoxStartTime_TextChanged;
            // 
            // comboBoxDuration
            // 
            comboBoxDuration.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest;
            comboBoxDuration.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            comboBoxDuration.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            comboBoxDuration.Enabled = false;
            comboBoxDuration.FormattingEnabled = true;
            comboBoxDuration.Location = new System.Drawing.Point(246, 267);
            comboBoxDuration.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            comboBoxDuration.Name = "comboBoxDuration";
            comboBoxDuration.Size = new System.Drawing.Size(84, 23);
            comboBoxDuration.TabIndex = 17;
            // 
            // comboBoxStartWeather
            // 
            comboBoxStartWeather.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest;
            comboBoxStartWeather.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            comboBoxStartWeather.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            comboBoxStartWeather.Enabled = false;
            comboBoxStartWeather.FormattingEnabled = true;
            comboBoxStartWeather.Location = new System.Drawing.Point(71, 330);
            comboBoxStartWeather.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            comboBoxStartWeather.Name = "comboBoxStartWeather";
            comboBoxStartWeather.Size = new System.Drawing.Size(84, 23);
            comboBoxStartWeather.TabIndex = 15;
            comboBoxStartWeather.SelectedIndexChanged += comboBoxStartWeather_SelectedIndexChanged;
            // 
            // label12
            // 
            label12.Location = new System.Drawing.Point(5, 333);
            label12.Margin = new System.Windows.Forms.Padding(2);
            label12.Name = "label12";
            label12.Size = new System.Drawing.Size(65, 16);
            label12.TabIndex = 14;
            label12.Text = "Weather:";
            label12.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // comboBoxStartSeason
            // 
            comboBoxStartSeason.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest;
            comboBoxStartSeason.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            comboBoxStartSeason.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            comboBoxStartSeason.Enabled = false;
            comboBoxStartSeason.FormattingEnabled = true;
            comboBoxStartSeason.Location = new System.Drawing.Point(71, 299);
            comboBoxStartSeason.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            comboBoxStartSeason.Name = "comboBoxStartSeason";
            comboBoxStartSeason.Size = new System.Drawing.Size(84, 23);
            comboBoxStartSeason.TabIndex = 13;
            comboBoxStartSeason.SelectedIndexChanged += comboBoxStartSeason_SelectedIndexChanged;
            // 
            // label10
            // 
            label10.Location = new System.Drawing.Point(167, 302);
            label10.Margin = new System.Windows.Forms.Padding(2);
            label10.Name = "label10";
            label10.Size = new System.Drawing.Size(78, 16);
            label10.TabIndex = 18;
            label10.Text = "Difficulty:";
            label10.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // comboBoxDifficulty
            // 
            comboBoxDifficulty.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest;
            comboBoxDifficulty.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            comboBoxDifficulty.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            comboBoxDifficulty.Enabled = false;
            comboBoxDifficulty.FormattingEnabled = true;
            comboBoxDifficulty.Location = new System.Drawing.Point(246, 299);
            comboBoxDifficulty.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            comboBoxDifficulty.Name = "comboBoxDifficulty";
            comboBoxDifficulty.Size = new System.Drawing.Size(84, 23);
            comboBoxDifficulty.TabIndex = 19;
            // 
            // label8
            // 
            label8.Location = new System.Drawing.Point(5, 302);
            label8.Margin = new System.Windows.Forms.Padding(2);
            label8.Name = "label8";
            label8.Size = new System.Drawing.Size(65, 16);
            label8.TabIndex = 12;
            label8.Text = "Season:";
            label8.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panelModeTimetable
            // 
            panelModeTimetable.Controls.Add(checkBoxTTWatchMode);
            panelModeTimetable.Controls.Add(labelTimetableWeatherFile);
            panelModeTimetable.Controls.Add(comboBoxTimetableWeatherFile);
            panelModeTimetable.Controls.Add(comboBoxTimetableDay);
            panelModeTimetable.Controls.Add(label22);
            panelModeTimetable.Controls.Add(comboBoxTimetableWeather);
            panelModeTimetable.Controls.Add(label20);
            panelModeTimetable.Controls.Add(comboBoxTimetableSeason);
            panelModeTimetable.Controls.Add(label21);
            panelModeTimetable.Controls.Add(labelTTStartLocation);
            panelModeTimetable.Controls.Add(comboBoxTTStartLocation);
            panelModeTimetable.Controls.Add(labelTTStartTime);
            panelModeTimetable.Controls.Add(comboBoxTTStartTime);
            panelModeTimetable.Controls.Add(label24);
            panelModeTimetable.Controls.Add(comboBoxTimetableTrain);
            panelModeTimetable.Controls.Add(label23);
            panelModeTimetable.Controls.Add(comboBoxTimetable);
            panelModeTimetable.Controls.Add(comboBoxTimetableSet);
            panelModeTimetable.Controls.Add(label15);
            panelModeTimetable.Location = new System.Drawing.Point(349, 137);
            panelModeTimetable.Margin = new System.Windows.Forms.Padding(0);
            panelModeTimetable.Name = "panelModeTimetable";
            panelModeTimetable.Size = new System.Drawing.Size(335, 336);
            panelModeTimetable.TabIndex = 10;
            panelModeTimetable.Visible = false;
            // 
            // checkBoxTTWatchMode
            // 
            checkBoxTTWatchMode.AutoSize = true;
            checkBoxTTWatchMode.Location = new System.Drawing.Point(201, 133);
            checkBoxTTWatchMode.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            checkBoxTTWatchMode.Name = "checkBoxTTWatchMode";
            checkBoxTTWatchMode.Size = new System.Drawing.Size(94, 19);
            checkBoxTTWatchMode.TabIndex = 5;
            checkBoxTTWatchMode.Text = "Watch Mode";
            checkBoxTTWatchMode.UseVisualStyleBackColor = true;
            checkBoxTTWatchMode.CheckedChanged += checkBoxTTWatchMode_CheckedChanged;
            // 
            // labelTimetableWeatherFile
            // 
            labelTimetableWeatherFile.AutoSize = true;
            labelTimetableWeatherFile.Location = new System.Drawing.Point(6, 298);
            labelTimetableWeatherFile.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            labelTimetableWeatherFile.Name = "labelTimetableWeatherFile";
            labelTimetableWeatherFile.Size = new System.Drawing.Size(75, 15);
            labelTimetableWeatherFile.TabIndex = 30;
            labelTimetableWeatherFile.Text = "Weather File:";
            labelTimetableWeatherFile.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // comboBoxTimetableWeatherFile
            // 
            comboBoxTimetableWeatherFile.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            comboBoxTimetableWeatherFile.FormattingEnabled = true;
            comboBoxTimetableWeatherFile.Location = new System.Drawing.Point(106, 294);
            comboBoxTimetableWeatherFile.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            comboBoxTimetableWeatherFile.Name = "comboBoxTimetableWeatherFile";
            comboBoxTimetableWeatherFile.Size = new System.Drawing.Size(224, 23);
            comboBoxTimetableWeatherFile.TabIndex = 29;
            // 
            // comboBoxTimetableDay
            // 
            comboBoxTimetableDay.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            comboBoxTimetableDay.Enabled = false;
            comboBoxTimetableDay.FormattingEnabled = true;
            comboBoxTimetableDay.Location = new System.Drawing.Point(106, 193);
            comboBoxTimetableDay.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            comboBoxTimetableDay.Name = "comboBoxTimetableDay";
            comboBoxTimetableDay.Size = new System.Drawing.Size(84, 23);
            comboBoxTimetableDay.TabIndex = 24;
            comboBoxTimetableDay.Visible = false;
            // 
            // label22
            // 
            label22.AutoSize = true;
            label22.Location = new System.Drawing.Point(6, 196);
            label22.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            label22.Name = "label22";
            label22.Size = new System.Drawing.Size(30, 15);
            label22.TabIndex = 23;
            label22.Text = "Day:";
            label22.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            label22.Visible = false;
            // 
            // comboBoxTimetableWeather
            // 
            comboBoxTimetableWeather.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest;
            comboBoxTimetableWeather.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            comboBoxTimetableWeather.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            comboBoxTimetableWeather.FormattingEnabled = true;
            comboBoxTimetableWeather.Location = new System.Drawing.Point(106, 256);
            comboBoxTimetableWeather.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            comboBoxTimetableWeather.Name = "comboBoxTimetableWeather";
            comboBoxTimetableWeather.Size = new System.Drawing.Size(84, 23);
            comboBoxTimetableWeather.TabIndex = 28;
            // 
            // label20
            // 
            label20.AutoSize = true;
            label20.Location = new System.Drawing.Point(6, 260);
            label20.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            label20.Name = "label20";
            label20.Size = new System.Drawing.Size(54, 15);
            label20.TabIndex = 27;
            label20.Text = "Weather:";
            label20.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // comboBoxTimetableSeason
            // 
            comboBoxTimetableSeason.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest;
            comboBoxTimetableSeason.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            comboBoxTimetableSeason.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            comboBoxTimetableSeason.FormattingEnabled = true;
            comboBoxTimetableSeason.Location = new System.Drawing.Point(106, 225);
            comboBoxTimetableSeason.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            comboBoxTimetableSeason.Name = "comboBoxTimetableSeason";
            comboBoxTimetableSeason.Size = new System.Drawing.Size(84, 23);
            comboBoxTimetableSeason.TabIndex = 26;
            // 
            // label21
            // 
            label21.AutoSize = true;
            label21.Location = new System.Drawing.Point(6, 228);
            label21.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            label21.Name = "label21";
            label21.Size = new System.Drawing.Size(47, 15);
            label21.TabIndex = 25;
            label21.Text = "Season:";
            label21.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // labelTTStartLocation
            // 
            labelTTStartLocation.AutoSize = true;
            labelTTStartLocation.Location = new System.Drawing.Point(4, 167);
            labelTTStartLocation.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            labelTTStartLocation.Name = "labelTTStartLocation";
            labelTTStartLocation.Size = new System.Drawing.Size(56, 15);
            labelTTStartLocation.TabIndex = 21;
            labelTTStartLocation.Text = "Location:";
            labelTTStartLocation.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // comboBoxTTStartLocation
            // 
            comboBoxTTStartLocation.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            comboBoxTTStartLocation.FormattingEnabled = true;
            comboBoxTTStartLocation.Location = new System.Drawing.Point(106, 164);
            comboBoxTTStartLocation.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            comboBoxTTStartLocation.Name = "comboBoxTTStartLocation";
            comboBoxTTStartLocation.Size = new System.Drawing.Size(224, 23);
            comboBoxTTStartLocation.TabIndex = 22;
            // 
            // labelTTStartTime
            // 
            labelTTStartTime.Location = new System.Drawing.Point(6, 138);
            labelTTStartTime.Margin = new System.Windows.Forms.Padding(2);
            labelTTStartTime.Name = "labelTTStartTime";
            labelTTStartTime.Size = new System.Drawing.Size(65, 16);
            labelTTStartTime.TabIndex = 19;
            labelTTStartTime.Text = "Time:";
            labelTTStartTime.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // comboBoxTTStartTime
            // 
            comboBoxTTStartTime.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            comboBoxTTStartTime.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            comboBoxTTStartTime.FormattingEnabled = true;
            comboBoxTTStartTime.Location = new System.Drawing.Point(108, 130);
            comboBoxTTStartTime.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            comboBoxTTStartTime.Name = "comboBoxTTStartTime";
            comboBoxTTStartTime.Size = new System.Drawing.Size(84, 23);
            comboBoxTTStartTime.TabIndex = 20;
            // 
            // label24
            // 
            label24.AutoSize = true;
            label24.Location = new System.Drawing.Point(6, 91);
            label24.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            label24.Name = "label24";
            label24.Size = new System.Drawing.Size(36, 15);
            label24.TabIndex = 4;
            label24.Text = "Train:";
            label24.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // comboBoxTimetableTrain
            // 
            comboBoxTimetableTrain.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            comboBoxTimetableTrain.FormattingEnabled = true;
            comboBoxTimetableTrain.Location = new System.Drawing.Point(106, 88);
            comboBoxTimetableTrain.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            comboBoxTimetableTrain.Name = "comboBoxTimetableTrain";
            comboBoxTimetableTrain.Size = new System.Drawing.Size(224, 23);
            comboBoxTimetableTrain.TabIndex = 5;
            comboBoxTimetableTrain.SelectedIndexChanged += comboBoxTimetableTrain_SelectedIndexChanged;
            // 
            // label23
            // 
            label23.AutoSize = true;
            label23.Location = new System.Drawing.Point(4, 60);
            label23.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            label23.Name = "label23";
            label23.Size = new System.Drawing.Size(63, 15);
            label23.TabIndex = 2;
            label23.Text = "Timetable:";
            label23.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // comboBoxTimetable
            // 
            comboBoxTimetable.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            comboBoxTimetable.FormattingEnabled = true;
            comboBoxTimetable.Location = new System.Drawing.Point(106, 57);
            comboBoxTimetable.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            comboBoxTimetable.Name = "comboBoxTimetable";
            comboBoxTimetable.Size = new System.Drawing.Size(224, 23);
            comboBoxTimetable.TabIndex = 3;
            comboBoxTimetable.SelectedIndexChanged += comboBoxTimetable_selectedIndexChanged;
            comboBoxTimetable.EnabledChanged += comboBoxTimetable_EnabledChanged;
            // 
            // comboBoxTimetableSet
            // 
            comboBoxTimetableSet.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            comboBoxTimetableSet.FormattingEnabled = true;
            comboBoxTimetableSet.Location = new System.Drawing.Point(4, 25);
            comboBoxTimetableSet.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            comboBoxTimetableSet.Name = "comboBoxTimetableSet";
            comboBoxTimetableSet.Size = new System.Drawing.Size(327, 23);
            comboBoxTimetableSet.TabIndex = 1;
            comboBoxTimetableSet.SelectedIndexChanged += comboBoxTimetableSet_SelectedIndexChanged;
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Location = new System.Drawing.Point(4, 3);
            label15.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            label15.Name = "label15";
            label15.Size = new System.Drawing.Size(81, 15);
            label15.TabIndex = 0;
            label15.Text = "Timetable set:";
            label15.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // testingToolStripMenuItem
            // 
            testingToolStripMenuItem.Name = "testingToolStripMenuItem";
            testingToolStripMenuItem.Size = new System.Drawing.Size(112, 22);
            testingToolStripMenuItem.Text = "Testing";
            testingToolStripMenuItem.Click += testingToolStripMenuItem_Click;
            // 
            // contextMenuStripTools
            // 
            contextMenuStripTools.ImageScalingSize = new System.Drawing.Size(20, 20);
            contextMenuStripTools.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { testingToolStripMenuItem });
            contextMenuStripTools.Name = "contextMenuStrip1";
            contextMenuStripTools.Size = new System.Drawing.Size(113, 26);
            // 
            // contextMenuStripDocuments
            // 
            contextMenuStripDocuments.ImageScalingSize = new System.Drawing.Size(20, 20);
            contextMenuStripDocuments.Name = "contextMenuStripDocuments";
            contextMenuStripDocuments.Size = new System.Drawing.Size(61, 4);
            // 
            // lblNotificationCount
            // 
            lblNotificationCount.BackColor = System.Drawing.Color.FromArgb(234, 0, 6);
            lblNotificationCount.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            lblNotificationCount.ForeColor = System.Drawing.Color.White;
            lblNotificationCount.Location = new System.Drawing.Point(965, 3);
            lblNotificationCount.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lblNotificationCount.Name = "lblNotificationCount";
            lblNotificationCount.Size = new System.Drawing.Size(9, 9);
            lblNotificationCount.TabIndex = 42;
            lblNotificationCount.Text = "1";
            lblNotificationCount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            lblNotificationCount.Visible = false;
            lblNotificationCount.Click += lblNotificationCount_Click;
            // 
            // pbNotificationsSome
            // 
            pbNotificationsSome.BackColor = System.Drawing.Color.Transparent;
            pbNotificationsSome.Image = Properties.Resources.chat_icon_new_message_transparent;
            pbNotificationsSome.Location = new System.Drawing.Point(939, 0);
            pbNotificationsSome.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            pbNotificationsSome.Name = "pbNotificationsSome";
            pbNotificationsSome.Size = new System.Drawing.Size(43, 36);
            pbNotificationsSome.TabIndex = 41;
            pbNotificationsSome.TabStop = false;
            ttNotifications.SetToolTip(pbNotificationsSome, "Notifications published by Open Rails");
            pbNotificationsSome.Visible = false;
            pbNotificationsSome.Click += pbNotificationsSome_Click;
            // 
            // pbNotificationsNone
            // 
            pbNotificationsNone.Image = Properties.Resources.chat_icon_no_message_transparent;
            pbNotificationsNone.InitialImage = (System.Drawing.Image)resources.GetObject("pbNotificationsNone.InitialImage");
            pbNotificationsNone.Location = new System.Drawing.Point(939, 0);
            pbNotificationsNone.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            pbNotificationsNone.Name = "pbNotificationsNone";
            pbNotificationsNone.Size = new System.Drawing.Size(43, 36);
            pbNotificationsNone.TabIndex = 40;
            pbNotificationsNone.TabStop = false;
            ttNotifications.SetToolTip(pbNotificationsNone, "Notifications published by Open Rails");
            pbNotificationsNone.Click += pbNotificationsNone_Click;
            // 
            // pictureBoxLogo
            // 
            pictureBoxLogo.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            pictureBoxLogo.Image = (System.Drawing.Image)resources.GetObject("pictureBoxLogo.Image");
            pictureBoxLogo.Location = new System.Drawing.Point(14, 545);
            pictureBoxLogo.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            pictureBoxLogo.Name = "pictureBoxLogo";
            pictureBoxLogo.Size = new System.Drawing.Size(75, 74);
            pictureBoxLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            pictureBoxLogo.TabIndex = 5;
            pictureBoxLogo.TabStop = false;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(996, 632);
            Controls.Add(lblNotificationCount);
            Controls.Add(panelModeTimetable);
            Controls.Add(panelModeActivity);
            Controls.Add(radioButtonModeTimetable);
            Controls.Add(radioButtonModeActivity);
            Controls.Add(label25);
            Controls.Add(panel1);
            Controls.Add(panelDetails);
            Controls.Add(comboBoxFolder);
            Controls.Add(label1);
            Controls.Add(groupBox3);
            Controls.Add(comboBoxRoute);
            Controls.Add(groupBox1);
            Controls.Add(pictureBoxLogo);
            Controls.Add(labelLogo);
            Controls.Add(label2);
            Controls.Add(pbNotificationsSome);
            Controls.Add(pbNotificationsNone);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
            Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            MaximizeBox = false;
            Name = "MainForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Open Rails";
            FormClosing += MainForm_FormClosing;
            Shown += MainForm_Shown;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox3.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panelModeActivity.ResumeLayout(false);
            panelModeActivity.PerformLayout();
            panelModeTimetable.ResumeLayout(false);
            panelModeTimetable.PerformLayout();
            contextMenuStripTools.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pbNotificationsSome).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbNotificationsNone).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxLogo).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.CheckBox checkBoxWindowed;
        private System.Windows.Forms.Button buttonStart;
        private System.Windows.Forms.Label labelLogo;
        private System.Windows.Forms.PictureBox pictureBoxLogo;
        private System.Windows.Forms.FolderBrowserDialog folderBrowserDialog;
        private System.Windows.Forms.CheckBox checkBoxWarnings;
        private System.Windows.Forms.Button buttonOptions;
        private System.Windows.Forms.Button buttonResume;
        private System.Windows.Forms.Button buttonTools;
        public System.Windows.Forms.ComboBox comboBoxFolder;
        public System.Windows.Forms.ComboBox comboBoxRoute;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.TextBox textBoxMPHost;
        private System.Windows.Forms.TextBox textBoxMPUser;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panelDetails;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label25;
        public System.Windows.Forms.RadioButton radioButtonModeActivity;
        private System.Windows.Forms.RadioButton radioButtonModeTimetable;
        private System.Windows.Forms.Panel panelModeActivity;
        private System.Windows.Forms.Label label3;
        public System.Windows.Forms.ComboBox comboBoxActivity;
        private System.Windows.Forms.Label label4;
        public System.Windows.Forms.ComboBox comboBoxLocomotive;
        public System.Windows.Forms.ComboBox comboBoxConsist;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        public System.Windows.Forms.ComboBox comboBoxStartAt;
        private System.Windows.Forms.Label label7;
        public System.Windows.Forms.ComboBox comboBoxHeadTo;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label9;
        public System.Windows.Forms.ComboBox comboBoxStartTime;
        private System.Windows.Forms.ComboBox comboBoxDuration;
        public System.Windows.Forms.ComboBox comboBoxStartWeather;
        private System.Windows.Forms.Label label12;
        public System.Windows.Forms.ComboBox comboBoxStartSeason;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.ComboBox comboBoxDifficulty;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Panel panelModeTimetable;
        private System.Windows.Forms.Label label24;
        private System.Windows.Forms.ComboBox comboBoxTimetableTrain;
        private System.Windows.Forms.Label label23;
        private System.Windows.Forms.ComboBox comboBoxTimetable;
        private System.Windows.Forms.ComboBox comboBoxTimetableSet;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.ToolStripMenuItem testingToolStripMenuItem;
        private System.Windows.Forms.ContextMenuStrip contextMenuStripTools;
        private System.Windows.Forms.Button buttonDocuments;
        private System.Windows.Forms.ContextMenuStrip contextMenuStripDocuments;
        private System.Windows.Forms.Button buttonDownloadContent;
        private System.Windows.Forms.Button buttonResumeMP;
        private System.Windows.Forms.RadioButton radioButtonMPServer;
        private System.Windows.Forms.RadioButton radioButtonMPClient;
        private System.Windows.Forms.Button buttonStartMP;
        private System.Windows.Forms.CheckBox checkDebriefActivityEval;
        private System.Windows.Forms.PictureBox pbNotificationsNone;
        private System.Windows.Forms.PictureBox pbNotificationsSome;
        private System.Windows.Forms.Label lblNotificationCount;
        private System.Windows.Forms.ToolTip ttNotifications;
        private System.Windows.Forms.CheckBox checkBoxTTWatchMode;
        private System.Windows.Forms.Label labelTimetableWeatherFile;
        private System.Windows.Forms.ComboBox comboBoxTimetableWeatherFile;
        private System.Windows.Forms.ComboBox comboBoxTimetableDay;
        private System.Windows.Forms.Label label22;
        private System.Windows.Forms.ComboBox comboBoxTimetableWeather;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.ComboBox comboBoxTimetableSeason;
        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.Label labelTTStartLocation;
        private System.Windows.Forms.ComboBox comboBoxTTStartLocation;
        private System.Windows.Forms.Label labelTTStartTime;
        public System.Windows.Forms.ComboBox comboBoxTTStartTime;
    }
}
