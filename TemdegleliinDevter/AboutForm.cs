using System;
using System.Drawing;
using System.Windows.Forms;

namespace TemdegleliinDevter
{
    public class AboutForm : Form
    {
        public AboutForm()
        {
            SetupAboutUI();
        }

        private void SetupAboutUI()
        {
            this.Text = "About";
            this.Size = new Size(470, 385);
            this.BackColor = Color.Teal;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;

            Font mainFont = new Font("Segoe UI", 12F, FontStyle.Regular);

            Label lblTitle = new Label
            {
                Text = "Тэмдэглэлийн дэвтэр",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 19F, FontStyle.Regular),
                AutoSize = true,
                Location = new Point(45, 32)
            };

            Label lblVersion = new Label
            {
                Text = "Version 1.0",
                ForeColor = Color.White,
                Font = mainFont,
                AutoSize = true,
                Location = new Point(45, 85)
            };

            Label lblCopyright = new Label
            {
                Text = "Copyright : © 2026 МЗБ-3 (МУБИС)",
                ForeColor = Color.White,
                Font = mainFont,
                AutoSize = true,
                Location = new Point(45, 122)
            };

            Label lblRights = new Label
            {
                Text = "All rights reserved",
                ForeColor = Color.White,
                Font = mainFont,
                AutoSize = true,
                Location = new Point(45, 159)
            };

            Label lblStudent = new Label
            {
                Text = "Оюутан: Б.Мягмардорж",
                ForeColor = Color.White,
                Font = mainFont,
                AutoSize = true,
                Location = new Point(45, 196)
            };

            Label lblCode = new Label
            {
                Text = "Оюутны код: M.IT24D032",
                ForeColor = Color.White,
                Font = mainFont,
                AutoSize = true,
                Location = new Point(45, 233)
            };

            Label lblCourse = new Label
            {
                Text = "Визуал програмчлал",
                ForeColor = Color.White,
                Font = mainFont,
                AutoSize = true,
                Location = new Point(45, 270)
            };

            Label lblYear = new Label
            {
                Text = "Курс 3",
                ForeColor = Color.White,
                Font = mainFont,
                AutoSize = true,
                Location = new Point(45, 307)
            };

            Button btnOK = new Button
            {
                Text = "OK",
                ForeColor = Color.Black,
                BackColor = Color.FromArgb(140, 155, 155),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Regular),
                Size = new Size(92, 32),
                Location = new Point(335, 320),
                DialogResult = DialogResult.OK
            };
            btnOK.FlatAppearance.BorderColor = Color.FromArgb(60, 80, 80);
            btnOK.Click += (s, e) => this.Close();

            this.AcceptButton = btnOK;
            this.Controls.AddRange(new Control[]
            {
                lblTitle,
                lblVersion,
                lblCopyright,
                lblRights,
                lblStudent,
                lblCode,
                lblCourse,
                lblYear,
                btnOK
            });
        }
    }
}