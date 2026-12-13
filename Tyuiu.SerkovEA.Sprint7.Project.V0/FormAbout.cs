using System;
using System.Windows.Forms;

namespace Tyuiu.SerkovEA.Sprint7.Project.V0
{
    public partial class FormAbout : Form
    {
        public FormAbout()
        {
            InitializeComponent();
        }

        private void buttonClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}