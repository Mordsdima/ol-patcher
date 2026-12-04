using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace OpenLive.Xbl.Patcher;

public partial class MainMenu : Form
{
    [DllImport("user32.dll", CharSet = CharSet.Auto)]
    private static extern Int32 SendMessage(
        IntPtr hWnd, 
        int msg, 
        int wParam, 
        [MarshalAs(UnmanagedType.LPWStr)] string lParam);

    private const int EM_SETCUEBANNER = 0x1501;
    
    private static void SetPlaceholder(TextBox textBox, string placeholderText)
    {
        SendMessage(textBox.Handle, EM_SETCUEBANNER, 0, placeholderText);
    }

    private const string CreateAccountLink = "https://xb.dxded.qzz.io/new-gamertag";
    
    public MainMenu()
    {
        InitializeComponent();
        Icon = System.Drawing.Icon.ExtractAssociatedIcon(Application.ExecutablePath);
    }

    private void MainMenu_Load(object sender, EventArgs e)
    {
        SetPlaceholder(TitlePath, "Title path...");
        Titles.Items.Add("System-wide");
        Titles.Items.AddRange([..TitleManager.DiscoverTitles()]);

        if (!TlsChecker.IsOsTls12Enabled())
        {
            MessageBox.Show(
                "This system does not have TLS 1.2 enabled (you're probably on Vista/XP, you should enable TLS 1.2 in Internet Options), you won't be able to connect to LIVE until you enable it.",
                "TLS 1.2 is disabled");
        }
    }

    private void Information_Click(object sender, EventArgs e)
    {
        MessageBox.Show("What did you expect here?");
    }

    private TitleManager.Title LoadUserTitleInformation(string path)
    {
        var cfgPath = Directory.EnumerateFiles(path).FirstOrDefault(x => x.Contains(".cfg"));
        if (cfgPath == null) 
            throw new NullReferenceException();
        
        // alright dawg that's good
        var title = TitleManager.ParseConfiguration(cfgPath);
        TitleIcon.ImageLocation = TitleManager.GetImageUrl(title.Id);
        TitleName.Text = title.Name;
        TitleId.Text = title.Id.ToString("X8");
        TitlePath.Text = title.Path;

        return title;
    }

    private void Titles_SelectedIndexChanged(object sender, EventArgs e)
    {
        switch (Titles.SelectedItem)
        {
            case string:
            {
                TitlePath.Text = "";
                TitlePath.Enabled = false;
                ChooseFolder.Enabled = false;
                TitleIcon.ImageLocation = "";
                TitleName.Text = "System-wide patching";
                TitleId.Text = "00000000";

                if (Patching.IsSystemPatched())
                {
                    ApplyPatchButton.Enabled = false;
                    RevertPatchButton.Enabled = true;
                }
                else
                {
                    ApplyPatchButton.Enabled = true;
                    RevertPatchButton.Enabled = false;
                }

                break;
            }
            case TitleManager.Title selectedTitle:
            {
                TitlePath.Text = selectedTitle.Path;
                TitlePath.Enabled = true;
                ChooseFolder.Enabled = true;
                TitleIcon.ImageLocation = TitleManager.GetImageUrl(selectedTitle.Id);
                TitleName.Text = selectedTitle.Name;
                TitleId.Text = selectedTitle.Id.ToString("X8");
                if (selectedTitle.Path == string.Empty)
                {
                    MessageBox.Show(
                        "We couldn't find path for this title (either you copied it from different computer or it was installed through means which don't register it, like Steam). You'll need to choose game path manually above to be able to patch it. Sorry about that.",
                        "Couldn't find game path.",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    ApplyPatchButton.Enabled = false;
                    RevertPatchButton.Enabled = false;
                }
                else
                {
                    if (selectedTitle.IsPatched())
                    {
                        ApplyPatchButton.Enabled = false;
                        RevertPatchButton.Enabled = true;
                    }
                    else
                    {
                        ApplyPatchButton.Enabled = true;
                        RevertPatchButton.Enabled = false;
                    }
                }

                break;
            }
        }
    }

    private void ChooseFolder_Click(object sender, EventArgs e)
    {
        using var folderDialog = new FolderBrowserDialog();
        folderDialog.Description = "Choose a title folder (folder with game executable)";
        folderDialog.ShowNewFolderButton = false;
        if (folderDialog.ShowDialog(this) == DialogResult.OK)
            TitlePath.Text = folderDialog.SelectedPath;
    }

    private void TitlePath_TextChanged(object sender, EventArgs e)
    {
        try
        {
            var title = LoadUserTitleInformation(TitlePath.Text);
            if (title.IsPatched())
            {
                ApplyPatchButton.Enabled = false;
                RevertPatchButton.Enabled = true;
            }
            else
            {
                ApplyPatchButton.Enabled = true;
                RevertPatchButton.Enabled = false;
            }
        }
        catch
        {
            TitleIcon.ImageLocation = "";
            TitleName.Text = "Invalid path specified.";
            TitleId.Text = "00000000";
        }
    }
    
    private void ApplyPatchButton_Click(object sender, EventArgs e)
    {
        try
        {
            switch (Titles.SelectedItem)
            {
                case string:
                    if (MessageBox.Show(
                            "Before installing system-wide mod you should revert patches in titles you're going to play because per-title & system-wide patches are not compatible with each other. Do you still want to continue?", 
                            "System-wide patch warning",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Question) == DialogResult.No)
                        return;
                    Patching.ApplyPatch(string.Empty);
                    break;
                default:
                    Patching.ApplyPatch(TitlePath.Text);
                    break;
            }

            MessageBox.Show(
                "Patch was successfully applied. Happy playing :D",
                "Successfully applied patch",
                MessageBoxButtons.OK,
                MessageBoxIcon.Asterisk);

            // mark shit properly
            ApplyPatchButton.Enabled = false;
            RevertPatchButton.Enabled = true;
        }
        catch
        {
            // okay?
        }
        
    }

    private void RevertPatchButton_Click(object sender, EventArgs e)
    {
        try
        {
            switch (Titles.SelectedItem)
            {
                case string:
                    Patching.RevertPatch(Environment.GetFolderPath(Environment.SpecialFolder.SystemX86), 0);
                    break;
                default:
                    var title = TitleManager.ParseConfigurationFromFolder(TitlePath.Text);
                    Patching.RevertPatch(title.Path, title.Id);
                    break;
            }

            MessageBox.Show(
                "Patch was successfully reverted. Happy playing :D",
                "Successfully reverted patch",
                MessageBoxButtons.OK,
                MessageBoxIcon.Asterisk);

            // mark shit correctly
            ApplyPatchButton.Enabled = true;
            RevertPatchButton.Enabled = false;
        }
        catch
        {
            // okay?
        }
    }
    
    private void CreateAccount_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
    {
        Process.Start(CreateAccountLink);
    }
}