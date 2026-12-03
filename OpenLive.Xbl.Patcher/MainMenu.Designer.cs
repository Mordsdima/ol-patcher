using System.ComponentModel;

namespace OpenLive.Xbl.Patcher;

partial class MainMenu
{
    /// <summary>
    /// Required designer variable.
    /// </summary>
    private IContainer components = null;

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
        this.Titles = new System.Windows.Forms.ListBox();
        this.ApplyPatchButton = new System.Windows.Forms.Button();
        this.RevertPatchButton = new System.Windows.Forms.Button();
        this.Information = new System.Windows.Forms.Label();
        this.TitleIcon = new System.Windows.Forms.PictureBox();
        this.label1 = new System.Windows.Forms.Label();
        this.TitleName = new System.Windows.Forms.TextBox();
        this.label2 = new System.Windows.Forms.Label();
        this.TitleId = new System.Windows.Forms.TextBox();
        this.TitlePath = new System.Windows.Forms.TextBox();
        this.ChooseFolder = new System.Windows.Forms.Button();
        this.DontHaveAccountLabel = new System.Windows.Forms.Label();
        this.CreateAccount = new System.Windows.Forms.LinkLabel();
        ((System.ComponentModel.ISupportInitialize)(this.TitleIcon)).BeginInit();
        this.SuspendLayout();
        // 
        // Titles
        // 
        this.Titles.FormattingEnabled = true;
        this.Titles.IntegralHeight = false;
        this.Titles.Location = new System.Drawing.Point(12, 13);
        this.Titles.Name = "Titles";
        this.Titles.Size = new System.Drawing.Size(195, 151);
        this.Titles.TabIndex = 0;
        this.Titles.SelectedIndexChanged += new System.EventHandler(this.Titles_SelectedIndexChanged);
        // 
        // ApplyPatchButton
        // 
        this.ApplyPatchButton.Enabled = false;
        this.ApplyPatchButton.Location = new System.Drawing.Point(506, 142);
        this.ApplyPatchButton.Name = "ApplyPatchButton";
        this.ApplyPatchButton.Size = new System.Drawing.Size(85, 22);
        this.ApplyPatchButton.TabIndex = 1;
        this.ApplyPatchButton.Text = "Apply patch";
        this.ApplyPatchButton.UseVisualStyleBackColor = true;
        this.ApplyPatchButton.Click += new System.EventHandler(this.ApplyPatchButton_Click);
        // 
        // RevertPatchButton
        // 
        this.RevertPatchButton.Enabled = false;
        this.RevertPatchButton.Location = new System.Drawing.Point(415, 142);
        this.RevertPatchButton.Name = "RevertPatchButton";
        this.RevertPatchButton.Size = new System.Drawing.Size(85, 22);
        this.RevertPatchButton.TabIndex = 2;
        this.RevertPatchButton.Text = "Revert patch";
        this.RevertPatchButton.UseVisualStyleBackColor = true;
        this.RevertPatchButton.Click += new System.EventHandler(this.RevertPatchButton_Click);
        // 
        // Information
        // 
        this.Information.Location = new System.Drawing.Point(210, 136);
        this.Information.Margin = new System.Windows.Forms.Padding(0);
        this.Information.Name = "Information";
        this.Information.Size = new System.Drawing.Size(194, 28);
        this.Information.TabIndex = 3;
        this.Information.Text = "This is build 1 of patcher.\r\nUse with caution.";
        this.Information.Click += new System.EventHandler(this.Information_Click);
        // 
        // TitleIcon
        // 
        this.TitleIcon.Location = new System.Drawing.Point(525, 67);
        this.TitleIcon.Name = "TitleIcon";
        this.TitleIcon.Size = new System.Drawing.Size(64, 64);
        this.TitleIcon.TabIndex = 4;
        this.TitleIcon.TabStop = false;
        // 
        // label1
        // 
        this.label1.Location = new System.Drawing.Point(340, 42);
        this.label1.Margin = new System.Windows.Forms.Padding(3, 55, 3, 3);
        this.label1.Name = "label1";
        this.label1.Padding = new System.Windows.Forms.Padding(0, 3, 0, 0);
        this.label1.Size = new System.Drawing.Size(67, 20);
        this.label1.TabIndex = 5;
        this.label1.Text = "Title name:";
        // 
        // TitleName
        // 
        this.TitleName.Enabled = false;
        this.TitleName.Font = new System.Drawing.Font("Courier New", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
        this.TitleName.Location = new System.Drawing.Point(404, 42);
        this.TitleName.Name = "TitleName";
        this.TitleName.ReadOnly = true;
        this.TitleName.Size = new System.Drawing.Size(185, 20);
        this.TitleName.TabIndex = 6;
        this.TitleName.Text = "Not selected.";
        // 
        // label2
        // 
        this.label2.Location = new System.Drawing.Point(340, 67);
        this.label2.Margin = new System.Windows.Forms.Padding(3, 55, 3, 3);
        this.label2.Name = "label2";
        this.label2.Padding = new System.Windows.Forms.Padding(0, 3, 0, 0);
        this.label2.Size = new System.Drawing.Size(67, 20);
        this.label2.TabIndex = 7;
        this.label2.Text = "Title ID:";
        // 
        // TitleId
        // 
        this.TitleId.Enabled = false;
        this.TitleId.Font = new System.Drawing.Font("Courier New", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
        this.TitleId.Location = new System.Drawing.Point(404, 68);
        this.TitleId.Name = "TitleId";
        this.TitleId.ReadOnly = true;
        this.TitleId.Size = new System.Drawing.Size(62, 20);
        this.TitleId.TabIndex = 8;
        this.TitleId.Text = "00000000";
        // 
        // TitlePath
        // 
        this.TitlePath.Location = new System.Drawing.Point(214, 13);
        this.TitlePath.Name = "TitlePath";
        this.TitlePath.Size = new System.Drawing.Size(305, 20);
        this.TitlePath.TabIndex = 9;
        this.TitlePath.TextChanged += new System.EventHandler(this.TitlePath_TextChanged);
        // 
        // ChooseFolder
        // 
        this.ChooseFolder.Location = new System.Drawing.Point(527, 13);
        this.ChooseFolder.Name = "ChooseFolder";
        this.ChooseFolder.Size = new System.Drawing.Size(64, 20);
        this.ChooseFolder.TabIndex = 10;
        this.ChooseFolder.Text = "Choose...";
        this.ChooseFolder.UseVisualStyleBackColor = true;
        this.ChooseFolder.Click += new System.EventHandler(this.ChooseFolder_Click);
        // 
        // DontHaveAccountLabel
        // 
        this.DontHaveAccountLabel.Location = new System.Drawing.Point(214, 42);
        this.DontHaveAccountLabel.Margin = new System.Windows.Forms.Padding(0);
        this.DontHaveAccountLabel.Name = "DontHaveAccountLabel";
        this.DontHaveAccountLabel.Padding = new System.Windows.Forms.Padding(0, 3, 0, 3);
        this.DontHaveAccountLabel.Size = new System.Drawing.Size(124, 20);
        this.DontHaveAccountLabel.TabIndex = 11;
        this.DontHaveAccountLabel.Text = "No gamertag?";
        // 
        // CreateAccount
        // 
        this.CreateAccount.Location = new System.Drawing.Point(214, 59);
        this.CreateAccount.Margin = new System.Windows.Forms.Padding(0);
        this.CreateAccount.Name = "CreateAccount";
        this.CreateAccount.Padding = new System.Windows.Forms.Padding(0, 3, 0, 3);
        this.CreateAccount.Size = new System.Drawing.Size(124, 20);
        this.CreateAccount.TabIndex = 12;
        this.CreateAccount.TabStop = true;
        this.CreateAccount.Text = "Create it now!";
        this.CreateAccount.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.CreateAccount_LinkClicked);
        // 
        // MainMenu
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.BackColor = System.Drawing.SystemColors.Control;
        this.ClientSize = new System.Drawing.Size(602, 175);
        this.Controls.Add(this.CreateAccount);
        this.Controls.Add(this.DontHaveAccountLabel);
        this.Controls.Add(this.ChooseFolder);
        this.Controls.Add(this.TitlePath);
        this.Controls.Add(this.TitleId);
        this.Controls.Add(this.label2);
        this.Controls.Add(this.TitleName);
        this.Controls.Add(this.label1);
        this.Controls.Add(this.TitleIcon);
        this.Controls.Add(this.Information);
        this.Controls.Add(this.RevertPatchButton);
        this.Controls.Add(this.ApplyPatchButton);
        this.Controls.Add(this.Titles);
        this.Location = new System.Drawing.Point(15, 15);
        this.Name = "MainMenu";
        this.Padding = new System.Windows.Forms.Padding(3, 0, 3, 0);
        this.Text = "Open Live patcher";
        this.Load += new System.EventHandler(this.MainMenu_Load);
        ((System.ComponentModel.ISupportInitialize)(this.TitleIcon)).EndInit();
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    private System.Windows.Forms.LinkLabel CreateAccount;

    private System.Windows.Forms.Label DontHaveAccountLabel;

    private System.Windows.Forms.Button ChooseFolder;

    private System.Windows.Forms.TextBox TitlePath;

    private System.Windows.Forms.TextBox TitleId;

    private System.Windows.Forms.Label label2;

    private System.Windows.Forms.TextBox TitleName;

    private System.Windows.Forms.Label label1;

    private System.Windows.Forms.PictureBox TitleIcon;

    private System.Windows.Forms.Label Information;

    private System.Windows.Forms.Button RevertPatchButton;

    public System.Windows.Forms.ListBox Titles;

    private System.Windows.Forms.Button ApplyPatchButton;

    #endregion
}