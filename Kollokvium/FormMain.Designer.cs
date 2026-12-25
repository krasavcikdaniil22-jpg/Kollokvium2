namespace Kollokvium
{
    partial class FormMain
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblTime = new System.Windows.Forms.Label();
            this.txtTime = new System.Windows.Forms.TextBox();
            this.lblSeats = new System.Windows.Forms.Label();
            this.txtSeats = new System.Windows.Forms.TextBox();
            this.btnAddSession = new System.Windows.Forms.Button();
            this.lblTickets = new System.Windows.Forms.Label();
            this.btnBook = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.chkAvailable = new System.Windows.Forms.CheckBox();
            this.lvSessions = new System.Windows.Forms.ListView();
            this.lblRevenue = new System.Windows.Forms.Label();
            this.lblSold = new System.Windows.Forms.Label();
            this.txtTickets = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // lblTime
            // 
            this.lblTime.AutoSize = true;
            this.lblTime.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblTime.Location = new System.Drawing.Point(29, 56);
            this.lblTime.Name = "lblTime";
            this.lblTime.Size = new System.Drawing.Size(143, 24);
            this.lblTime.TabIndex = 0;
            this.lblTime.Text = "Время(ЧЧ:ММ):";
            // 
            // txtTime
            // 
            this.txtTime.Location = new System.Drawing.Point(33, 83);
            this.txtTime.Name = "txtTime";
            this.txtTime.Size = new System.Drawing.Size(100, 20);
            this.txtTime.TabIndex = 1;
            this.txtTime.Text = "12:30";
            // 
            // lblSeats
            // 
            this.lblSeats.AutoSize = true;
            this.lblSeats.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblSeats.Location = new System.Drawing.Point(225, 83);
            this.lblSeats.Name = "lblSeats";
            this.lblSeats.Size = new System.Drawing.Size(124, 24);
            this.lblSeats.TabIndex = 2;
            this.lblSeats.Text = "Мест в зале:";
            // 
            // txtSeats
            // 
            this.txtSeats.Location = new System.Drawing.Point(229, 127);
            this.txtSeats.Name = "txtSeats";
            this.txtSeats.Size = new System.Drawing.Size(100, 20);
            this.txtSeats.TabIndex = 3;
            this.txtSeats.Text = "60";
            // 
            // btnAddSession
            // 
            this.btnAddSession.Location = new System.Drawing.Point(360, 127);
            this.btnAddSession.Name = "btnAddSession";
            this.btnAddSession.Size = new System.Drawing.Size(130, 23);
            this.btnAddSession.TabIndex = 4;
            this.btnAddSession.Text = "Добавить сеанс";
            this.btnAddSession.UseVisualStyleBackColor = true;
            this.btnAddSession.Click += new System.EventHandler(this.btnAddSession_Click);
            // 
            // lblTickets
            // 
            this.lblTickets.AutoSize = true;
            this.lblTickets.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblTickets.Location = new System.Drawing.Point(29, 130);
            this.lblTickets.Name = "lblTickets";
            this.lblTickets.Size = new System.Drawing.Size(148, 24);
            this.lblTickets.TabIndex = 5;
            this.lblTickets.Text = "Число билетов:";
            // 
            // btnBook
            // 
            this.btnBook.Location = new System.Drawing.Point(220, 167);
            this.btnBook.Name = "btnBook";
            this.btnBook.Size = new System.Drawing.Size(109, 23);
            this.btnBook.TabIndex = 6;
            this.btnBook.Text = "Забронировать";
            this.btnBook.UseVisualStyleBackColor = true;
            this.btnBook.Click += new System.EventHandler(this.btnBook_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(360, 168);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(130, 23);
            this.btnCancel.TabIndex = 7;
            this.btnCancel.Text = "Отменить сеанс";
            this.btnCancel.UseVisualStyleBackColor = true;
            // 
            // chkAvailable
            // 
            this.chkAvailable.AutoSize = true;
            this.chkAvailable.Location = new System.Drawing.Point(518, 168);
            this.chkAvailable.Name = "chkAvailable";
            this.chkAvailable.Size = new System.Drawing.Size(193, 17);
            this.chkAvailable.TabIndex = 8;
            this.chkAvailable.Text = "Только со свободными местами";
            this.chkAvailable.UseVisualStyleBackColor = true;
            // 
            // lvSessions
            // 
            this.lvSessions.FullRowSelect = true;
            this.lvSessions.HideSelection = false;
            this.lvSessions.Location = new System.Drawing.Point(40, 229);
            this.lvSessions.MultiSelect = false;
            this.lvSessions.Name = "lvSessions";
            this.lvSessions.Size = new System.Drawing.Size(620, 350);
            this.lvSessions.TabIndex = 9;
            this.lvSessions.UseCompatibleStateImageBehavior = false;
            this.lvSessions.View = System.Windows.Forms.View.Details;
            // 
            // lblRevenue
            // 
            this.lblRevenue.AutoSize = true;
            this.lblRevenue.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblRevenue.Location = new System.Drawing.Point(37, 608);
            this.lblRevenue.Name = "lblRevenue";
            this.lblRevenue.Size = new System.Drawing.Size(140, 24);
            this.lblRevenue.TabIndex = 10;
            this.lblRevenue.Text = "Выручка: 0 руб";
            // 
            // lblSold
            // 
            this.lblSold.AutoSize = true;
            this.lblSold.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblSold.Location = new System.Drawing.Point(216, 608);
            this.lblSold.Name = "lblSold";
            this.lblSold.Size = new System.Drawing.Size(189, 24);
            this.lblSold.TabIndex = 11;
            this.lblSold.Text = "Продано билетов: 0";
            // 
            // txtTickets
            // 
            this.txtTickets.Location = new System.Drawing.Point(33, 171);
            this.txtTickets.Name = "txtTickets";
            this.txtTickets.Size = new System.Drawing.Size(100, 20);
            this.txtTickets.TabIndex = 12;
            this.txtTickets.Text = "150";
            // 
            // FormMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1201, 693);
            this.Controls.Add(this.txtTickets);
            this.Controls.Add(this.lblSold);
            this.Controls.Add(this.lblRevenue);
            this.Controls.Add(this.lvSessions);
            this.Controls.Add(this.chkAvailable);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnBook);
            this.Controls.Add(this.lblTickets);
            this.Controls.Add(this.btnAddSession);
            this.Controls.Add(this.txtSeats);
            this.Controls.Add(this.lblSeats);
            this.Controls.Add(this.txtTime);
            this.Controls.Add(this.lblTime);
            this.Name = "FormMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Кинотеатр";
            this.Load += new System.EventHandler(this.FormMain_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTime;
        private System.Windows.Forms.TextBox txtTime;
        private System.Windows.Forms.Label lblSeats;
        private System.Windows.Forms.TextBox txtSeats;
        private System.Windows.Forms.Button btnAddSession;
        private System.Windows.Forms.Label lblTickets;
        private System.Windows.Forms.Button btnBook;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.CheckBox chkAvailable;
        private System.Windows.Forms.ListView lvSessions;
        private System.Windows.Forms.Label lblRevenue;
        private System.Windows.Forms.Label lblSold;
        private System.Windows.Forms.TextBox txtTickets;
    }
}

