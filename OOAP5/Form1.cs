using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OOAP5
{
    public partial class Form1 : Form
    {
        GameFacade game = new GameFacade();
        public Form1()
        {
            InitializeComponent();
            cmbRace.Items.AddRange(new[] { "Людина", "Троль", "Орк" });
            cmbWeapon.Items.AddRange(new[] { "Лук", "Меч", "Булава", "Кинджал", "Сокира" });
            cmbShield.Items.AddRange(new[] { "Дерев'яний щит", "Металевий щит" });
        }
        private void btnCreate_Click(object sender, EventArgs e)
        {
            var c = game.CreateCharacter(cmbRace.Text, cmbWeapon.Text, cmbShield.Text);
            lstCharacters.Items.Add(c); // Налаштуйте DisplayMember або перевизначте ToString()
        }

        private void lstCharacters_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstCharacters.SelectedItem is ICharacter selected)
            {
                txtAnalysis.Text = game.GetAnalysis(selected);
            }
        }
    }
}
