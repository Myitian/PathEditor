using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Security;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PathEditor
{
    public partial class MainForm : Form
    {
        private bool updateProtect = false;

        public MainForm()
        {
            InitializeComponent();
        }

        private IEnumerable<string> LoadEnvironmentPath(bool isUser = false)
        {
            string? rawPath;
            using (RegistryKey environment = isUser ?
                Registry.CurrentUser.OpenSubKey(@"Environment") :
                Registry.LocalMachine.OpenSubKey(@"SYSTEM\CurrentControlSet\Control\Session Manager\Environment"))
                rawPath = environment.GetValue("Path", null, RegistryValueOptions.DoNotExpandEnvironmentNames) as string;
            if (rawPath is null)
                yield break;

            string sub;
            int start = 0;
            bool quoted = false;
            bool parsed = false;
            for (int i = 0; i < rawPath.Length; i++)
                switch (rawPath[i])
                {
                    case ';' when !quoted:
                        if (!parsed)
                        {
                            sub = rawPath.Substring(start, i - start);
                            if (!string.IsNullOrWhiteSpace(sub))
                                yield return sub.Trim();
                        }
                        parsed = false;
                        start = i + 1;
                        break;
                    case '"' when quoted:
                        sub = rawPath.Substring(start, i - start);
                        if (!string.IsNullOrWhiteSpace(sub))
                            yield return sub.Trim();
                        int next = rawPath.IndexOf(';', i);
                        if (next == -1)
                            i = rawPath.Length - 1;
                        else
                            i = next - 1;
                        parsed = true;
                        quoted = false;
                        break;
                    case '"':
                        quoted = true;
                        start = i + 1;
                        break;
                }

            sub = rawPath.Substring(start);
            if (!string.IsNullOrWhiteSpace(sub))
                yield return sub.Trim();
        }

        private void ReloadItems()
        {
            LB_Main.BeginUpdate();
            LB_Main.Items.Clear();
            foreach (string path in LoadEnvironmentPath(RB_User.Checked))
                LB_Main.Items.Add(path);
            LB_Main.EndUpdate();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            ReloadItems();
        }

        private void B_Reload_Click(object sender, EventArgs e)
        {
            ReloadItems();
        }

        private void TB_Main_TextChanged(object sender, EventArgs e)
        {
            if (!updateProtect && LB_Main.SelectedIndex >= 0)
            {
                updateProtect = true;
                LB_Main.Items[LB_Main.SelectedIndex] = TB_Main.Text;
                updateProtect = false;
            }
        }

        private void LB_Main_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!updateProtect && LB_Main.SelectedIndex >= 0)
            {
                updateProtect = true;
                TB_Main.Text = LB_Main.SelectedItem as string;
                updateProtect = false;
            }
        }

        private void B_New_Click(object sender, EventArgs e)
        {
            if (LB_Main.SelectedIndex >= 0 || string.IsNullOrWhiteSpace(TB_Main.Text))
                LB_Main.SelectedIndex = LB_Main.Items.Add("<新建值>");
            else
                LB_Main.SelectedIndex = LB_Main.Items.Add(TB_Main.Text);
        }

        private void B_Delete_Click(object sender, EventArgs e)
        {
            if (LB_Main.SelectedIndex >= 0)
                LB_Main.Items.RemoveAt(LB_Main.SelectedIndex);
        }

        private void B_MoveUp_Click(object sender, EventArgs e)
        {
            int i = LB_Main.SelectedIndex;
            if (i > 0)
            {
                updateProtect = true;
                object temp = LB_Main.Items[i];
                LB_Main.Items[i] = LB_Main.Items[i - 1];
                LB_Main.Items[i - 1] = temp;
                updateProtect = false;
                LB_Main.SelectedIndex = i - 1;
            }
        }

        private void B_MoveDown_Click(object sender, EventArgs e)
        {
            int i = LB_Main.SelectedIndex;
            if (i < LB_Main.Items.Count - 1)
            {
                updateProtect = true;
                object temp = LB_Main.Items[i];
                LB_Main.Items[i] = LB_Main.Items[i + 1];
                LB_Main.Items[i + 1] = temp;
                updateProtect = false;
                LB_Main.SelectedIndex = i + 1;
            }
        }

        private void B_Confirm_Click(object sender, EventArgs e)
        {
            StringBuilder sb = new();
            foreach (string p in LB_Main.Items)
            {
                string path = p.Trim();
                if (string.IsNullOrEmpty(path))
                    continue;
                if (path.Any(c => "\"/|<>".Contains(c) || c < ' '))
                {
                    MessageBox.Show("路径组件既不能包含任何控制字符，也不能包含以下任何字符:\n/ \" < > |", "编辑路径组件");
                    return;
                }
                if (sb.Length != 0)
                    sb.Append(';');
                if (path.Contains(';'))
                    sb.Append('"').Append(path).Append('"');
                else
                    sb.Append(path);
            }
            try
            {
                using RegistryKey environment = RB_User.Checked ?
                    Registry.CurrentUser.OpenSubKey(@"Environment", true) :
                    Registry.LocalMachine.OpenSubKey(@"SYSTEM\CurrentControlSet\Control\Session Manager\Environment", true);
                environment.SetValue("Path", sb.ToString(), RegistryValueKind.ExpandString);
            }
            catch (SecurityException)
            {
                MessageBox.Show("无权编辑该注册表。\n请使用管理员权限启动程序进行编辑。", Text);
            }
        }
    }
}
