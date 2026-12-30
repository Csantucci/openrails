namespace Menu {
    partial class TestingForm {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose( bool disposing ) {
            if( disposing && (components != null) ) {
                components.Dispose();
            }
            base.Dispose( disposing );
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            var dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            var dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            var dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            var dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            var resources = new System.ComponentModel.ComponentResourceManager(typeof(TestingForm));
            buttonTestAll = new System.Windows.Forms.Button();
            buttonTest = new System.Windows.Forms.Button();
            buttonCancel = new System.Windows.Forms.Button();
            buttonSummary = new System.Windows.Forms.Button();
            gridTestActivities = new System.Windows.Forms.DataGridView();
            toTestDataGridViewCheckBoxColumn = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            activityFilePathDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            defaultSortDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            routeDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            activityDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            testedDataGridViewCheckBoxColumn = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            passedDataGridViewCheckBoxColumn = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            errorsDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            loadDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            fpsDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            blankDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            testBindingSource = new System.Windows.Forms.BindingSource(components);
            buttonDetails = new System.Windows.Forms.Button();
            checkBoxOverride = new System.Windows.Forms.CheckBox();
            buttonNoSort = new System.Windows.Forms.Button();
            panelTests = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)gridTestActivities).BeginInit();
            ((System.ComponentModel.ISupportInitialize)testBindingSource).BeginInit();
            panelTests.SuspendLayout();
            SuspendLayout();
            // 
            // buttonTestAll
            // 
            buttonTestAll.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            buttonTestAll.Location = new System.Drawing.Point(14, 509);
            buttonTestAll.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            buttonTestAll.Name = "buttonTestAll";
            buttonTestAll.Size = new System.Drawing.Size(88, 27);
            buttonTestAll.TabIndex = 1;
            buttonTestAll.Text = "Test all";
            buttonTestAll.UseVisualStyleBackColor = true;
            buttonTestAll.Click += buttonTestAll_Click;
            // 
            // buttonTest
            // 
            buttonTest.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            buttonTest.Location = new System.Drawing.Point(108, 509);
            buttonTest.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            buttonTest.Name = "buttonTest";
            buttonTest.Size = new System.Drawing.Size(88, 27);
            buttonTest.TabIndex = 2;
            buttonTest.Text = "Test";
            buttonTest.UseVisualStyleBackColor = true;
            buttonTest.Click += buttonTest_Click;
            // 
            // buttonCancel
            // 
            buttonCancel.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            buttonCancel.Location = new System.Drawing.Point(203, 509);
            buttonCancel.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new System.Drawing.Size(88, 27);
            buttonCancel.TabIndex = 3;
            buttonCancel.Text = "Cancel";
            buttonCancel.UseVisualStyleBackColor = true;
            buttonCancel.Click += buttonCancel_Click;
            // 
            // buttonSummary
            // 
            buttonSummary.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            buttonSummary.Location = new System.Drawing.Point(765, 509);
            buttonSummary.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            buttonSummary.Name = "buttonSummary";
            buttonSummary.Size = new System.Drawing.Size(88, 27);
            buttonSummary.TabIndex = 6;
            buttonSummary.Text = "Summary";
            buttonSummary.UseVisualStyleBackColor = true;
            buttonSummary.Click += buttonSummary_Click;
            // 
            // gridTestActivities
            // 
            gridTestActivities.AllowUserToAddRows = false;
            gridTestActivities.AllowUserToDeleteRows = false;
            gridTestActivities.AutoGenerateColumns = false;
            gridTestActivities.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            gridTestActivities.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            gridTestActivities.BackgroundColor = System.Drawing.SystemColors.Window;
            gridTestActivities.BorderStyle = System.Windows.Forms.BorderStyle.None;
            gridTestActivities.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            gridTestActivities.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            gridTestActivities.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            gridTestActivities.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            gridTestActivities.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { toTestDataGridViewCheckBoxColumn, activityFilePathDataGridViewTextBoxColumn, defaultSortDataGridViewTextBoxColumn, routeDataGridViewTextBoxColumn, activityDataGridViewTextBoxColumn, testedDataGridViewCheckBoxColumn, passedDataGridViewCheckBoxColumn, errorsDataGridViewTextBoxColumn, loadDataGridViewTextBoxColumn, fpsDataGridViewTextBoxColumn, blankDataGridViewTextBoxColumn });
            gridTestActivities.DataSource = testBindingSource;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            gridTestActivities.DefaultCellStyle = dataGridViewCellStyle4;
            gridTestActivities.Dock = System.Windows.Forms.DockStyle.Fill;
            gridTestActivities.Location = new System.Drawing.Point(0, 0);
            gridTestActivities.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            gridTestActivities.Name = "gridTestActivities";
            gridTestActivities.ReadOnly = true;
            gridTestActivities.RowHeadersVisible = false;
            gridTestActivities.RowTemplate.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            gridTestActivities.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            gridTestActivities.Size = new System.Drawing.Size(931, 486);
            gridTestActivities.TabIndex = 0;
            // 
            // toTestDataGridViewCheckBoxColumn
            // 
            toTestDataGridViewCheckBoxColumn.DataPropertyName = "ToTest";
            toTestDataGridViewCheckBoxColumn.HeaderText = "ToTest";
            toTestDataGridViewCheckBoxColumn.Name = "toTestDataGridViewCheckBoxColumn";
            toTestDataGridViewCheckBoxColumn.ReadOnly = true;
            toTestDataGridViewCheckBoxColumn.Visible = false;
            toTestDataGridViewCheckBoxColumn.Width = 47;
            // 
            // activityFilePathDataGridViewTextBoxColumn
            // 
            activityFilePathDataGridViewTextBoxColumn.DataPropertyName = "ActivityFilePath";
            activityFilePathDataGridViewTextBoxColumn.HeaderText = "ActivityFilePath";
            activityFilePathDataGridViewTextBoxColumn.Name = "activityFilePathDataGridViewTextBoxColumn";
            activityFilePathDataGridViewTextBoxColumn.ReadOnly = true;
            activityFilePathDataGridViewTextBoxColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            activityFilePathDataGridViewTextBoxColumn.Visible = false;
            activityFilePathDataGridViewTextBoxColumn.Width = 85;
            // 
            // defaultSortDataGridViewTextBoxColumn
            // 
            defaultSortDataGridViewTextBoxColumn.DataPropertyName = "DefaultSort";
            defaultSortDataGridViewTextBoxColumn.HeaderText = "DefaultSort";
            defaultSortDataGridViewTextBoxColumn.Name = "defaultSortDataGridViewTextBoxColumn";
            defaultSortDataGridViewTextBoxColumn.ReadOnly = true;
            defaultSortDataGridViewTextBoxColumn.Visible = false;
            defaultSortDataGridViewTextBoxColumn.Width = 85;
            // 
            // routeDataGridViewTextBoxColumn
            // 
            routeDataGridViewTextBoxColumn.DataPropertyName = "Route";
            routeDataGridViewTextBoxColumn.HeaderText = "Route";
            routeDataGridViewTextBoxColumn.Name = "routeDataGridViewTextBoxColumn";
            routeDataGridViewTextBoxColumn.ReadOnly = true;
            routeDataGridViewTextBoxColumn.Width = 61;
            // 
            // activityDataGridViewTextBoxColumn
            // 
            activityDataGridViewTextBoxColumn.DataPropertyName = "Activity";
            activityDataGridViewTextBoxColumn.HeaderText = "Activity";
            activityDataGridViewTextBoxColumn.Name = "activityDataGridViewTextBoxColumn";
            activityDataGridViewTextBoxColumn.ReadOnly = true;
            activityDataGridViewTextBoxColumn.Width = 66;
            // 
            // testedDataGridViewCheckBoxColumn
            // 
            testedDataGridViewCheckBoxColumn.DataPropertyName = "Tested";
            testedDataGridViewCheckBoxColumn.HeaderText = "Tested";
            testedDataGridViewCheckBoxColumn.Name = "testedDataGridViewCheckBoxColumn";
            testedDataGridViewCheckBoxColumn.ReadOnly = true;
            testedDataGridViewCheckBoxColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            testedDataGridViewCheckBoxColumn.Width = 65;
            // 
            // passedDataGridViewCheckBoxColumn
            // 
            passedDataGridViewCheckBoxColumn.DataPropertyName = "Passed";
            passedDataGridViewCheckBoxColumn.HeaderText = "Passed";
            passedDataGridViewCheckBoxColumn.Name = "passedDataGridViewCheckBoxColumn";
            passedDataGridViewCheckBoxColumn.ReadOnly = true;
            passedDataGridViewCheckBoxColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            passedDataGridViewCheckBoxColumn.Width = 67;
            // 
            // errorsDataGridViewTextBoxColumn
            // 
            errorsDataGridViewTextBoxColumn.DataPropertyName = "Errors";
            errorsDataGridViewTextBoxColumn.HeaderText = "Errors";
            errorsDataGridViewTextBoxColumn.Name = "errorsDataGridViewTextBoxColumn";
            errorsDataGridViewTextBoxColumn.ReadOnly = true;
            errorsDataGridViewTextBoxColumn.Width = 59;
            // 
            // loadDataGridViewTextBoxColumn
            // 
            loadDataGridViewTextBoxColumn.DataPropertyName = "Load";
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            loadDataGridViewTextBoxColumn.DefaultCellStyle = dataGridViewCellStyle2;
            loadDataGridViewTextBoxColumn.HeaderText = "Load";
            loadDataGridViewTextBoxColumn.Name = "loadDataGridViewTextBoxColumn";
            loadDataGridViewTextBoxColumn.ReadOnly = true;
            loadDataGridViewTextBoxColumn.Width = 56;
            // 
            // fpsDataGridViewTextBoxColumn
            // 
            fpsDataGridViewTextBoxColumn.DataPropertyName = "FPS";
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            fpsDataGridViewTextBoxColumn.DefaultCellStyle = dataGridViewCellStyle3;
            fpsDataGridViewTextBoxColumn.HeaderText = "FPS";
            fpsDataGridViewTextBoxColumn.Name = "fpsDataGridViewTextBoxColumn";
            fpsDataGridViewTextBoxColumn.ReadOnly = true;
            fpsDataGridViewTextBoxColumn.Width = 52;
            // 
            // blankDataGridViewTextBoxColumn
            // 
            blankDataGridViewTextBoxColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            blankDataGridViewTextBoxColumn.HeaderText = "";
            blankDataGridViewTextBoxColumn.Name = "blankDataGridViewTextBoxColumn";
            blankDataGridViewTextBoxColumn.ReadOnly = true;
            blankDataGridViewTextBoxColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // testBindingSource
            // 
            testBindingSource.DataSource = typeof(TestActivity);
            // 
            // buttonDetails
            // 
            buttonDetails.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            buttonDetails.Location = new System.Drawing.Point(860, 509);
            buttonDetails.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            buttonDetails.Name = "buttonDetails";
            buttonDetails.Size = new System.Drawing.Size(88, 27);
            buttonDetails.TabIndex = 7;
            buttonDetails.Text = "Details";
            buttonDetails.UseVisualStyleBackColor = true;
            buttonDetails.Click += buttonDetails_Click;
            // 
            // checkBoxOverride
            // 
            checkBoxOverride.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            checkBoxOverride.Location = new System.Drawing.Point(298, 509);
            checkBoxOverride.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            checkBoxOverride.Name = "checkBoxOverride";
            checkBoxOverride.Size = new System.Drawing.Size(366, 27);
            checkBoxOverride.TabIndex = 4;
            checkBoxOverride.Text = "Override user settings when running tests";
            checkBoxOverride.UseVisualStyleBackColor = true;
            // 
            // buttonNoSort
            // 
            buttonNoSort.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            buttonNoSort.Location = new System.Drawing.Point(671, 509);
            buttonNoSort.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            buttonNoSort.Name = "buttonNoSort";
            buttonNoSort.Size = new System.Drawing.Size(88, 27);
            buttonNoSort.TabIndex = 5;
            buttonNoSort.Text = "Clear sort";
            buttonNoSort.UseVisualStyleBackColor = true;
            buttonNoSort.Click += buttonNoSort_Click;
            // 
            // panelTests
            // 
            panelTests.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            panelTests.Controls.Add(gridTestActivities);
            panelTests.Location = new System.Drawing.Point(14, 14);
            panelTests.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            panelTests.Name = "panelTests";
            panelTests.Size = new System.Drawing.Size(933, 488);
            panelTests.TabIndex = 13;
            // 
            // TestingForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(961, 549);
            Controls.Add(panelTests);
            Controls.Add(buttonNoSort);
            Controls.Add(buttonDetails);
            Controls.Add(buttonSummary);
            Controls.Add(checkBoxOverride);
            Controls.Add(buttonCancel);
            Controls.Add(buttonTest);
            Controls.Add(buttonTestAll);
            Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
            Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            MinimizeBox = false;
            Name = "TestingForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Testing";
            FormClosing += TestingForm_FormClosing;
            ((System.ComponentModel.ISupportInitialize)gridTestActivities).EndInit();
            ((System.ComponentModel.ISupportInitialize)testBindingSource).EndInit();
            panelTests.ResumeLayout(false);
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button buttonTestAll;
        private System.Windows.Forms.Button buttonTest;
        private System.Windows.Forms.Button buttonCancel;
        private System.Windows.Forms.Button buttonSummary;
        private System.Windows.Forms.DataGridView gridTestActivities;
        private System.Windows.Forms.BindingSource testBindingSource;
        private System.Windows.Forms.Button buttonDetails;
        private System.Windows.Forms.CheckBox checkBoxOverride;
        private System.Windows.Forms.Button buttonNoSort;
        private System.Windows.Forms.DataGridViewCheckBoxColumn toTestDataGridViewCheckBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn activityFilePathDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn defaultSortDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn routeDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn activityDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewCheckBoxColumn testedDataGridViewCheckBoxColumn;
        private System.Windows.Forms.DataGridViewCheckBoxColumn passedDataGridViewCheckBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn errorsDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn loadDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn fpsDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn blankDataGridViewTextBoxColumn;
        private System.Windows.Forms.Panel panelTests;
    }
}
