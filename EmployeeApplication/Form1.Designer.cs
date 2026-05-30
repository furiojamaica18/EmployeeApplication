namespace EmployeeApplication
{
    partial class frmComputeSalary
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
            this.lblfirstname = new System.Windows.Forms.Label();
            this.lblLastname = new System.Windows.Forms.Label();
            this.lbldep = new System.Windows.Forms.Label();
            this.lblJob = new System.Windows.Forms.Label();
            this.lblrph = new System.Windows.Forms.Label();
            this.lblthw = new System.Windows.Forms.Label();
            this.txtfn = new System.Windows.Forms.TextBox();
            this.txtln = new System.Windows.Forms.TextBox();
            this.txtdep = new System.Windows.Forms.TextBox();
            this.txtjob = new System.Windows.Forms.TextBox();
            this.txtrph = new System.Windows.Forms.TextBox();
            this.txtthw = new System.Windows.Forms.TextBox();
            this.btncompute = new System.Windows.Forms.Button();
            this.lblfname = new System.Windows.Forms.Label();
            this.lblLname = new System.Windows.Forms.Label();
            this.lblbs = new System.Windows.Forms.Label();
            this.lblfnres = new System.Windows.Forms.Label();
            this.lblLnres = new System.Windows.Forms.Label();
            this.lblbsres = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblfirstname
            // 
            this.lblfirstname.AutoSize = true;
            this.lblfirstname.BackColor = System.Drawing.Color.Transparent;
            this.lblfirstname.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblfirstname.Location = new System.Drawing.Point(12, 27);
            this.lblfirstname.Name = "lblfirstname";
            this.lblfirstname.Size = new System.Drawing.Size(103, 24);
            this.lblfirstname.TabIndex = 0;
            this.lblfirstname.Text = "First name:";
            // 
            // lblLastname
            // 
            this.lblLastname.AutoSize = true;
            this.lblLastname.BackColor = System.Drawing.Color.Transparent;
            this.lblLastname.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLastname.Location = new System.Drawing.Point(365, 27);
            this.lblLastname.Name = "lblLastname";
            this.lblLastname.Size = new System.Drawing.Size(101, 24);
            this.lblLastname.TabIndex = 1;
            this.lblLastname.Text = "Last name:";
            // 
            // lbldep
            // 
            this.lbldep.AutoSize = true;
            this.lbldep.BackColor = System.Drawing.Color.Transparent;
            this.lbldep.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbldep.Location = new System.Drawing.Point(12, 93);
            this.lbldep.Name = "lbldep";
            this.lbldep.Size = new System.Drawing.Size(112, 24);
            this.lbldep.TabIndex = 2;
            this.lbldep.Text = "Department:";
            // 
            // lblJob
            // 
            this.lblJob.AutoSize = true;
            this.lblJob.BackColor = System.Drawing.Color.Transparent;
            this.lblJob.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblJob.Location = new System.Drawing.Point(365, 93);
            this.lblJob.Name = "lblJob";
            this.lblJob.Size = new System.Drawing.Size(78, 24);
            this.lblJob.TabIndex = 3;
            this.lblJob.Text = "Job title:";
            // 
            // lblrph
            // 
            this.lblrph.AutoSize = true;
            this.lblrph.BackColor = System.Drawing.Color.Transparent;
            this.lblrph.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblrph.Location = new System.Drawing.Point(12, 198);
            this.lblrph.Name = "lblrph";
            this.lblrph.Size = new System.Drawing.Size(130, 24);
            this.lblrph.TabIndex = 4;
            this.lblrph.Text = "Rate per hour:";
            // 
            // lblthw
            // 
            this.lblthw.AutoSize = true;
            this.lblthw.BackColor = System.Drawing.Color.Transparent;
            this.lblthw.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblthw.Location = new System.Drawing.Point(365, 198);
            this.lblthw.Name = "lblthw";
            this.lblthw.Size = new System.Drawing.Size(176, 24);
            this.lblthw.TabIndex = 5;
            this.lblthw.Text = "Total hours worked:";
            // 
            // txtfn
            // 
            this.txtfn.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtfn.Location = new System.Drawing.Point(16, 54);
            this.txtfn.Name = "txtfn";
            this.txtfn.Size = new System.Drawing.Size(336, 26);
            this.txtfn.TabIndex = 6;
            // 
            // txtln
            // 
            this.txtln.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtln.Location = new System.Drawing.Point(369, 54);
            this.txtln.Name = "txtln";
            this.txtln.Size = new System.Drawing.Size(336, 26);
            this.txtln.TabIndex = 7;
            // 
            // txtdep
            // 
            this.txtdep.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtdep.Location = new System.Drawing.Point(16, 120);
            this.txtdep.Name = "txtdep";
            this.txtdep.Size = new System.Drawing.Size(336, 26);
            this.txtdep.TabIndex = 8;
            // 
            // txtjob
            // 
            this.txtjob.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtjob.Location = new System.Drawing.Point(369, 120);
            this.txtjob.Name = "txtjob";
            this.txtjob.Size = new System.Drawing.Size(336, 26);
            this.txtjob.TabIndex = 9;
            // 
            // txtrph
            // 
            this.txtrph.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtrph.Location = new System.Drawing.Point(16, 225);
            this.txtrph.Name = "txtrph";
            this.txtrph.Size = new System.Drawing.Size(336, 26);
            this.txtrph.TabIndex = 10;
            // 
            // txtthw
            // 
            this.txtthw.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtthw.Location = new System.Drawing.Point(369, 225);
            this.txtthw.Name = "txtthw";
            this.txtthw.Size = new System.Drawing.Size(336, 26);
            this.txtthw.TabIndex = 11;
            // 
            // btncompute
            // 
            this.btncompute.BackColor = System.Drawing.Color.MediumSeaGreen;
            this.btncompute.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btncompute.ForeColor = System.Drawing.Color.White;
            this.btncompute.Location = new System.Drawing.Point(250, 257);
            this.btncompute.Name = "btncompute";
            this.btncompute.Size = new System.Drawing.Size(203, 36);
            this.btncompute.TabIndex = 12;
            this.btncompute.Text = "Compute Salary";
            this.btncompute.UseVisualStyleBackColor = false;
            this.btncompute.Click += new System.EventHandler(this.btncompute_Click);
            // 
            // lblfname
            // 
            this.lblfname.AutoSize = true;
            this.lblfname.BackColor = System.Drawing.Color.Transparent;
            this.lblfname.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblfname.Location = new System.Drawing.Point(12, 334);
            this.lblfname.Name = "lblfname";
            this.lblfname.Size = new System.Drawing.Size(103, 24);
            this.lblfname.TabIndex = 13;
            this.lblfname.Text = "First name:";
            // 
            // lblLname
            // 
            this.lblLname.AutoSize = true;
            this.lblLname.BackColor = System.Drawing.Color.Transparent;
            this.lblLname.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLname.Location = new System.Drawing.Point(12, 373);
            this.lblLname.Name = "lblLname";
            this.lblLname.Size = new System.Drawing.Size(101, 24);
            this.lblLname.TabIndex = 14;
            this.lblLname.Text = "Last name:";
            // 
            // lblbs
            // 
            this.lblbs.AutoSize = true;
            this.lblbs.BackColor = System.Drawing.Color.Transparent;
            this.lblbs.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblbs.Location = new System.Drawing.Point(12, 410);
            this.lblbs.Name = "lblbs";
            this.lblbs.Size = new System.Drawing.Size(116, 24);
            this.lblbs.TabIndex = 15;
            this.lblbs.Text = "Basic Salary:";
            this.lblbs.Click += new System.EventHandler(this.label3_Click);
            // 
            // lblfnres
            // 
            this.lblfnres.AutoSize = true;
            this.lblfnres.BackColor = System.Drawing.Color.Transparent;
            this.lblfnres.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblfnres.Location = new System.Drawing.Point(146, 334);
            this.lblfnres.Name = "lblfnres";
            this.lblfnres.Size = new System.Drawing.Size(156, 24);
            this.lblfnres.TabIndex = 16;
            this.lblfnres.Text = "<first name here>";
            // 
            // lblLnres
            // 
            this.lblLnres.AutoSize = true;
            this.lblLnres.BackColor = System.Drawing.Color.Transparent;
            this.lblLnres.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLnres.Location = new System.Drawing.Point(146, 373);
            this.lblLnres.Name = "lblLnres";
            this.lblLnres.Size = new System.Drawing.Size(156, 24);
            this.lblLnres.TabIndex = 17;
            this.lblLnres.Text = "<last name here>";
            // 
            // lblbsres
            // 
            this.lblbsres.AutoSize = true;
            this.lblbsres.BackColor = System.Drawing.Color.Transparent;
            this.lblbsres.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblbsres.Location = new System.Drawing.Point(146, 410);
            this.lblbsres.Name = "lblbsres";
            this.lblbsres.Size = new System.Drawing.Size(55, 24);
            this.lblbsres.TabIndex = 18;
            this.lblbsres.Text = "00.00";
            // 
            // frmComputeSalary
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightSteelBlue;
            this.BackgroundImage = global::EmployeeApplication.Properties.Resources.green_bgt;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(739, 459);
            this.Controls.Add(this.lblbsres);
            this.Controls.Add(this.lblLnres);
            this.Controls.Add(this.lblfnres);
            this.Controls.Add(this.lblbs);
            this.Controls.Add(this.lblLname);
            this.Controls.Add(this.lblfname);
            this.Controls.Add(this.btncompute);
            this.Controls.Add(this.txtthw);
            this.Controls.Add(this.txtrph);
            this.Controls.Add(this.txtjob);
            this.Controls.Add(this.txtdep);
            this.Controls.Add(this.txtln);
            this.Controls.Add(this.txtfn);
            this.Controls.Add(this.lblthw);
            this.Controls.Add(this.lblrph);
            this.Controls.Add(this.lblJob);
            this.Controls.Add(this.lbldep);
            this.Controls.Add(this.lblLastname);
            this.Controls.Add(this.lblfirstname);
            this.Name = "frmComputeSalary";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblfirstname;
        private System.Windows.Forms.Label lblLastname;
        private System.Windows.Forms.Label lbldep;
        private System.Windows.Forms.Label lblJob;
        private System.Windows.Forms.Label lblrph;
        private System.Windows.Forms.Label lblthw;
        private System.Windows.Forms.TextBox txtfn;
        private System.Windows.Forms.TextBox txtln;
        private System.Windows.Forms.TextBox txtdep;
        private System.Windows.Forms.TextBox txtjob;
        private System.Windows.Forms.TextBox txtrph;
        private System.Windows.Forms.TextBox txtthw;
        private System.Windows.Forms.Button btncompute;
        private System.Windows.Forms.Label lblfname;
        private System.Windows.Forms.Label lblLname;
        private System.Windows.Forms.Label lblbs;
        private System.Windows.Forms.Label lblfnres;
        private System.Windows.Forms.Label lblLnres;
        private System.Windows.Forms.Label lblbsres;
    }
}

