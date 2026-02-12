using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using The_Big_Adventure.entities;

namespace The_Big_Adventure
{
    public partial class MainForm : Form
    {
        private Player player = null;
        public MainForm()
        {
            InitializeComponent();
            this.player = new Player("Герой", 20, 20, 10, 10);

            this.player.EquipWeapon(new entities.Weapon("Меч", 100, 25));
            this.player.EquipArmor(new entities.Armor("Шкіряна броня", 80, 15));
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void Event_Click(object sender, EventArgs e)
        {

        }
    }
}
