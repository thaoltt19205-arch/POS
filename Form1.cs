using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace POS
{
    public partial class Form1 : Form
    {
        private string _RoleID;
        private string _username;
        public Form1(string roleid, string username)
        {
            InitializeComponent();
            this._RoleID = roleid;
            this._username = username;
            ApplyRolePermissions();
        }
        private void ApplyRolePermissions()
        { 
            if (_RoleID == "1")
            {
                staffToolStripMenuItem.DropDownItems.Add(changePasswordToolStripMenuItem);
                staffToolStripMenuItem.DropDownItems.Add(LogoutToolStripMenuItem);
                this.adminToolStripMenuItem.Visible = true;
                this.adminToolStripMenuItem.Visible = true;
                this.managerToolStripMenuItem.Visible = true;
            }
            else if (_RoleID == "2")
            {
                this.adminToolStripMenuItem.Visible = false;
                managerToolStripMenuItem.DropDownItems.Add(changePasswordToolStripMenuItem);
                managerToolStripMenuItem.DropDownItems.Add(LogoutToolStripMenuItem);
            }
            else if (_RoleID == "3")
            {
                staffToolStripMenuItem.DropDownItems.Add(changePasswordToolStripMenuItem);
                staffToolStripMenuItem.DropDownItems.Add(LogoutToolStripMenuItem);
                this.adminToolStripMenuItem.Visible = false;
                this.managerToolStripMenuItem.Visible = false;
            }
        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void ??ngXu?tToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
