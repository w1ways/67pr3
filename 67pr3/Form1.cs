using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Entity;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using _67pr3.ModelEF;

namespace _67pr3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
		ModelEF.ModelEF model = new ModelEF.ModelEF();
		

        private void Form1_Load(object sender, EventArgs e)
		{
			StartLoadData();
		}

		private void bindingNavigatorDeleteItem_Click(object sender, EventArgs e)
		{
			SaveData();
		}

		private void usersBindingNavigatorSaveItem_Click(object sender, EventArgs e)
		{
			SaveData();
		}
        

        private void loginLabel_Click(object sender, EventArgs e)
        {

        }

        private void usersDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void passwordLabel_Click(object sender, EventArgs e)
        {

        }

        private void passwordTextBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void role_NameLabel_Click(object sender, EventArgs e)
        {

        }

        private void role_NameComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        private void StartLoadData()
        {
            model.Users.Load();
            role_NameComboBox.DataSource = model.Roles.ToList();
            usersBindingSource.DataSource = model.Users.Local.ToBindingList();
        }

            


	private void SaveData()
		{
			try
			{
				Validate();
				usersBindingSource.EndEdit();
				usersBindingSource.ResetBindings(true);
				model.SaveChanges();
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
				StartLoadData();
			}
		}

        private void first_NameLabel_Click(object sender, EventArgs e)
        {

        }

        private void first_NameTextBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void bindingNavigatorAddNewItem_Click(object sender, EventArgs e)
        {
            role_NameComboBox.SelectedIndex = 0;
        }
    }
}
