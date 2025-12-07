namespace DiplodokVetClinic
{
    partial class Form2
    {
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Очистка ресурсов формы.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        private void InitializeComponent()
        {
            this.panelHeader = new System.Windows.Forms.Panel();
            this.labelHeaderTitle = new System.Windows.Forms.Label();
            this.labelOwnerName = new System.Windows.Forms.Label();
            this.labelPhone = new System.Windows.Forms.Label();
            this.labelPetName = new System.Windows.Forms.Label();
            this.labelSpecies = new System.Windows.Forms.Label();
            this.labelBreed = new System.Windows.Forms.Label();
            this.labelAge = new System.Windows.Forms.Label();
            this.labelDate = new System.Windows.Forms.Label();
            this.labelTime = new System.Windows.Forms.Label();
            this.labelService = new System.Windows.Forms.Label();
            this.labelComment = new System.Windows.Forms.Label();
            this.textBoxOwnerName = new System.Windows.Forms.TextBox();
            this.textBoxPhone = new System.Windows.Forms.TextBox();
            this.textBoxPetName = new System.Windows.Forms.TextBox();
            this.textBoxSpecies = new System.Windows.Forms.TextBox();
            this.textBoxBreed = new System.Windows.Forms.TextBox();
            this.textBoxAge = new System.Windows.Forms.TextBox();
            this.dateTimePickerDate = new System.Windows.Forms.DateTimePicker();
            this.maskedTextBoxTime = new System.Windows.Forms.MaskedTextBox();
            this.textBoxService = new System.Windows.Forms.TextBox();
            this.textBoxComment = new System.Windows.Forms.TextBox();
            this.buttonSave = new System.Windows.Forms.Button();
            this.buttonInfo = new System.Windows.Forms.Button();
            this.panelHeader.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(139)))), ((int)(((byte)(87)))));
            this.panelHeader.Controls.Add(this.labelHeaderTitle);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(544, 60);
            this.panelHeader.TabIndex = 0;
            // 
            // labelHeaderTitle
            // 
            this.labelHeaderTitle.AutoSize = true;
            this.labelHeaderTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.labelHeaderTitle.ForeColor = System.Drawing.Color.White;
            this.labelHeaderTitle.Location = new System.Drawing.Point(12, 19);
            this.labelHeaderTitle.Name = "labelHeaderTitle";
            this.labelHeaderTitle.Size = new System.Drawing.Size(250, 20);
            this.labelHeaderTitle.TabIndex = 0;
            this.labelHeaderTitle.Text = "Запись питомца в \"Диплодок\"";
            // 
            // labelOwnerName
            // 
            this.labelOwnerName.AutoSize = true;
            this.labelOwnerName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.labelOwnerName.Location = new System.Drawing.Point(24, 80);
            this.labelOwnerName.Name = "labelOwnerName";
            this.labelOwnerName.Size = new System.Drawing.Size(104, 15);
            this.labelOwnerName.TabIndex = 1;
            this.labelOwnerName.Text = "ФИО владельца:";
            // 
            // labelPhone
            // 
            this.labelPhone.AutoSize = true;
            this.labelPhone.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.labelPhone.Location = new System.Drawing.Point(24, 110);
            this.labelPhone.Name = "labelPhone";
            this.labelPhone.Size = new System.Drawing.Size(59, 15);
            this.labelPhone.TabIndex = 2;
            this.labelPhone.Text = "Телефон:";
            // 
            // labelPetName
            // 
            this.labelPetName.AutoSize = true;
            this.labelPetName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.labelPetName.Location = new System.Drawing.Point(24, 140);
            this.labelPetName.Name = "labelPetName";
            this.labelPetName.Size = new System.Drawing.Size(101, 15);
            this.labelPetName.TabIndex = 3;
            this.labelPetName.Text = "Кличка питомца:";
            // 
            // labelSpecies
            // 
            this.labelSpecies.AutoSize = true;
            this.labelSpecies.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.labelSpecies.Location = new System.Drawing.Point(24, 170);
            this.labelSpecies.Name = "labelSpecies";
            this.labelSpecies.Size = new System.Drawing.Size(32, 15);
            this.labelSpecies.TabIndex = 4;
            this.labelSpecies.Text = "Вид:";
            // 
            // labelBreed
            // 
            this.labelBreed.AutoSize = true;
            this.labelBreed.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.labelBreed.Location = new System.Drawing.Point(24, 200);
            this.labelBreed.Name = "labelBreed";
            this.labelBreed.Size = new System.Drawing.Size(51, 15);
            this.labelBreed.TabIndex = 5;
            this.labelBreed.Text = "Порода:";
            // 
            // labelAge
            // 
            this.labelAge.AutoSize = true;
            this.labelAge.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.labelAge.Location = new System.Drawing.Point(24, 230);
            this.labelAge.Name = "labelAge";
            this.labelAge.Size = new System.Drawing.Size(57, 15);
            this.labelAge.TabIndex = 6;
            this.labelAge.Text = "Возраст:";
            // 
            // labelDate
            // 
            this.labelDate.AutoSize = true;
            this.labelDate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.labelDate.Location = new System.Drawing.Point(24, 260);
            this.labelDate.Name = "labelDate";
            this.labelDate.Size = new System.Drawing.Size(84, 15);
            this.labelDate.TabIndex = 7;
            this.labelDate.Text = "Дата приёма:";
            // 
            // labelTime
            // 
            this.labelTime.AutoSize = true;
            this.labelTime.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.labelTime.Location = new System.Drawing.Point(24, 290);
            this.labelTime.Name = "labelTime";
            this.labelTime.Size = new System.Drawing.Size(90, 15);
            this.labelTime.TabIndex = 8;
            this.labelTime.Text = "Время приёма:";
            // 
            // labelService
            // 
            this.labelService.AutoSize = true;
            this.labelService.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.labelService.Location = new System.Drawing.Point(24, 320);
            this.labelService.Name = "labelService";
            this.labelService.Size = new System.Drawing.Size(48, 15);
            this.labelService.TabIndex = 9;
            this.labelService.Text = "Услуга:";
            // 
            // labelComment
            // 
            this.labelComment.AutoSize = true;
            this.labelComment.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.labelComment.Location = new System.Drawing.Point(24, 350);
            this.labelComment.Name = "labelComment";
            this.labelComment.Size = new System.Drawing.Size(85, 15);
            this.labelComment.TabIndex = 10;
            this.labelComment.Text = "Комментарий:";
            // 
            // textBoxOwnerName
            // 
            this.textBoxOwnerName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.textBoxOwnerName.Location = new System.Drawing.Point(140, 77);
            this.textBoxOwnerName.Name = "textBoxOwnerName";
            this.textBoxOwnerName.Size = new System.Drawing.Size(200, 23);
            this.textBoxOwnerName.TabIndex = 11;
            // 
            // textBoxPhone
            // 
            this.textBoxPhone.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.textBoxPhone.Location = new System.Drawing.Point(140, 107);
            this.textBoxPhone.Name = "textBoxPhone";
            this.textBoxPhone.Size = new System.Drawing.Size(200, 23);
            this.textBoxPhone.TabIndex = 12;
            // 
            // textBoxPetName
            // 
            this.textBoxPetName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.textBoxPetName.Location = new System.Drawing.Point(140, 137);
            this.textBoxPetName.Name = "textBoxPetName";
            this.textBoxPetName.Size = new System.Drawing.Size(200, 23);
            this.textBoxPetName.TabIndex = 13;
            // 
            // textBoxSpecies
            // 
            this.textBoxSpecies.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.textBoxSpecies.Location = new System.Drawing.Point(140, 167);
            this.textBoxSpecies.Name = "textBoxSpecies";
            this.textBoxSpecies.Size = new System.Drawing.Size(200, 23);
            this.textBoxSpecies.TabIndex = 14;
            // 
            // textBoxBreed
            // 
            this.textBoxBreed.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.textBoxBreed.Location = new System.Drawing.Point(140, 197);
            this.textBoxBreed.Name = "textBoxBreed";
            this.textBoxBreed.Size = new System.Drawing.Size(200, 23);
            this.textBoxBreed.TabIndex = 15;
            // 
            // textBoxAge
            // 
            this.textBoxAge.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.textBoxAge.Location = new System.Drawing.Point(140, 227);
            this.textBoxAge.Name = "textBoxAge";
            this.textBoxAge.Size = new System.Drawing.Size(60, 23);
            this.textBoxAge.TabIndex = 16;
            // 
            // dateTimePickerDate
            // 
            this.dateTimePickerDate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dateTimePickerDate.Location = new System.Drawing.Point(140, 257);
            this.dateTimePickerDate.Name = "dateTimePickerDate";
            this.dateTimePickerDate.Size = new System.Drawing.Size(200, 23);
            this.dateTimePickerDate.TabIndex = 17;
            // 
            // maskedTextBoxTime
            // 
            this.maskedTextBoxTime.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.maskedTextBoxTime.Location = new System.Drawing.Point(140, 287);
            this.maskedTextBoxTime.Mask = "00:00";
            this.maskedTextBoxTime.Name = "maskedTextBoxTime";
            this.maskedTextBoxTime.Size = new System.Drawing.Size(60, 23);
            this.maskedTextBoxTime.TabIndex = 18;
            this.maskedTextBoxTime.ValidatingType = typeof(System.DateTime);
            // 
            // textBoxService
            // 
            this.textBoxService.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.textBoxService.Location = new System.Drawing.Point(140, 317);
            this.textBoxService.Name = "textBoxService";
            this.textBoxService.Size = new System.Drawing.Size(200, 23);
            this.textBoxService.TabIndex = 19;
            // 
            // textBoxComment
            // 
            this.textBoxComment.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.textBoxComment.Location = new System.Drawing.Point(140, 347);
            this.textBoxComment.Multiline = true;
            this.textBoxComment.Name = "textBoxComment";
            this.textBoxComment.Size = new System.Drawing.Size(360, 60);
            this.textBoxComment.TabIndex = 20;
            // 
            // buttonSave
            // 
            this.buttonSave.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.buttonSave.Location = new System.Drawing.Point(140, 420);
            this.buttonSave.Name = "buttonSave";
            this.buttonSave.Size = new System.Drawing.Size(140, 32);
            this.buttonSave.TabIndex = 21;
            this.buttonSave.Text = "Сохранить запись";
            this.buttonSave.UseVisualStyleBackColor = true;
            this.buttonSave.Click += new System.EventHandler(this.buttonSave_Click);
            // 
            // buttonInfo
            // 
            this.buttonInfo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.buttonInfo.Location = new System.Drawing.Point(290, 420);
            this.buttonInfo.Name = "buttonInfo";
            this.buttonInfo.Size = new System.Drawing.Size(210, 32);
            this.buttonInfo.TabIndex = 22;
            this.buttonInfo.Text = "Общая информация о клинике";
            this.buttonInfo.UseVisualStyleBackColor = true;
            this.buttonInfo.Click += new System.EventHandler(this.buttonInfo_Click);
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(544, 471);
            this.Controls.Add(this.buttonInfo);
            this.Controls.Add(this.buttonSave);
            this.Controls.Add(this.textBoxComment);
            this.Controls.Add(this.textBoxService);
            this.Controls.Add(this.maskedTextBoxTime);
            this.Controls.Add(this.dateTimePickerDate);
            this.Controls.Add(this.textBoxAge);
            this.Controls.Add(this.textBoxBreed);
            this.Controls.Add(this.textBoxSpecies);
            this.Controls.Add(this.textBoxPetName);
            this.Controls.Add(this.textBoxPhone);
            this.Controls.Add(this.textBoxOwnerName);
            this.Controls.Add(this.labelComment);
            this.Controls.Add(this.labelService);
            this.Controls.Add(this.labelTime);
            this.Controls.Add(this.labelDate);
            this.Controls.Add(this.labelAge);
            this.Controls.Add(this.labelBreed);
            this.Controls.Add(this.labelSpecies);
            this.Controls.Add(this.labelPetName);
            this.Controls.Add(this.labelPhone);
            this.Controls.Add(this.labelOwnerName);
            this.Controls.Add(this.panelHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "Form2";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Запись питомца - Диплодок";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form2_FormClosing);
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label labelHeaderTitle;
        private System.Windows.Forms.Label labelOwnerName;
        private System.Windows.Forms.Label labelPhone;
        private System.Windows.Forms.Label labelPetName;
        private System.Windows.Forms.Label labelSpecies;
        private System.Windows.Forms.Label labelBreed;
        private System.Windows.Forms.Label labelAge;
        private System.Windows.Forms.Label labelDate;
        private System.Windows.Forms.Label labelTime;
        private System.Windows.Forms.Label labelService;
        private System.Windows.Forms.Label labelComment;
        private System.Windows.Forms.TextBox textBoxOwnerName;
        private System.Windows.Forms.TextBox textBoxPhone;
        private System.Windows.Forms.TextBox textBoxPetName;
        private System.Windows.Forms.TextBox textBoxSpecies;
        private System.Windows.Forms.TextBox textBoxBreed;
        private System.Windows.Forms.TextBox textBoxAge;
        private System.Windows.Forms.DateTimePicker dateTimePickerDate;
        private System.Windows.Forms.MaskedTextBox maskedTextBoxTime;
        private System.Windows.Forms.TextBox textBoxService;
        private System.Windows.Forms.TextBox textBoxComment;
        private System.Windows.Forms.Button buttonSave;
        private System.Windows.Forms.Button buttonInfo;
    }
}
