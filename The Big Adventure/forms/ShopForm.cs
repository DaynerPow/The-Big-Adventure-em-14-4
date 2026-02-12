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
using The_Big_Adventure.game;
using The_Big_Adventure.entities.baseEntity;

namespace The_Big_Adventure
{
    public partial class ShopForm : Form
    {
        private Player player;
        private List<Item> shopItems = new List<Item>();
        private bool isWeaponShop;

        public ShopForm(Player player)
        {
            InitializeComponent();
            this.player = player;

            GenerateShop();
            UpdateMoney();
        }

        private void GenerateShop()
        {
            Random rand = new Random();
            isWeaponShop = rand.Next(2) == 0;

            shopItems.Clear();
            listBoxItems.Items.Clear();

            if (isWeaponShop)
            {
                lblShopType.Text = "Магазин зброї";

                WeaponGenerator generator = new WeaponGenerator();
                List<Weapon> weapons = generator.generateWeapons(5);

                for (int i = 0; i < weapons.Count; i++)
                {
                    shopItems.Add(weapons[i]);

                    listBoxItems.Items.Add(weapons[i].getName() +
                                           " | Атака: " + weapons[i].getAttack() +
                                           " | Ціна: " + weapons[i].getPrice()
                    );
                }
            }
            else
            {
                lblShopType.Text = "Магазин захисту";

                ArmorGenerator generator = new ArmorGenerator();
                List<Armor> armors = generator.generateArmors(5);

                for (int i = 0; i < armors.Count; i++)
                {
                    shopItems.Add(armors[i]);

                    listBoxItems.Items.Add(armors[i].getName() +
                                           " | Захист: " + armors[i].getDefence() +
                                           " | Ціна: " + armors[i].getPrice()
                    );
                }
            }
        }

        private void UpdateMoney()
        {
            lblMoney.Text = "Гроші: " + player.GetMoney();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int index = listBoxItems.SelectedIndex;

            if (index == -1)
            {
                MessageBox.Show("Оберіть предмет!");
                return;
            }

            Item selectedItem = shopItems[index];

            if (player.BuyAndEquip(selectedItem))
            {
                shopItems.RemoveAt(index);
                listBoxItems.Items.RemoveAt(index);

                UpdateMoney();

                MessageBox.Show("Предмет куплено");
            }
            else
            {
                MessageBox.Show("Недостатньо грошей");
            }

        }

        private void lblShopType_Click(object sender, EventArgs e)
        {

        }
    }
}
