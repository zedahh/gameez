using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace gamee
{
    public partial class Form1 : Form
    {
        private Hero hero;
        private Enemy enemy;
        private Random rand = new Random();
        public Form1()
        {
            InitializeComponent();
            hero = new Hero("Hero", 100, 10, 20, 20, 10);
            enemy = new Enemy("Enemy AI", 100, 8, 15, 25, 15);

            
          

            UpdateUI();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            PerformHeroAttack(hero.NormalAttack);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            
        }

        private void PerformHeroAttack(Func<Character, string> attackMethod)
        {
            string result = attackMethod(enemy);
            textBox1.AppendText(result + "\n");

            hero.ReduceCooldown(); 
            UpdateUI();
            CheckGameOver();

            if (enemy.Health > 0)
            {
                PerformEnemyAttack();
            }
        }
        private void PerformEnemyAttack()
        {
            string result = enemy.AIAction(hero);
            textBox1.AppendText(result + "\n");
            UpdateUI();
            CheckGameOver();
        }
        private void UpdateUI()
        {
            label1.Text = $"HP: {hero.Health}";
            label2.Text = $"HP: {enemy.Health}";
            progressBar1.Value = Math.Max(0, hero.Health);
            progressBar2.Value = Math.Max(0, enemy.Health);
        }
        private void CheckGameOver()
        {
            if (hero.Health <= 0)
            {
                MessageBox.Show("You Lost!", "Game Over");
                button1.Enabled = button2.Enabled = button3.Enabled = false;
            }
            else if (enemy.Health <= 0)
            {
                MessageBox.Show("You Won!", "Victory");
                button1.Enabled = button2.Enabled = button3.Enabled = false;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            PerformHeroAttack(hero.PowerAttack);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            string result = hero.Heal();
            textBox1.AppendText(result + "\n");
            UpdateUI();

            if (enemy.Health > 0)
            {
                PerformEnemyAttack();
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            hero = new Hero("Hero", 100, 10, 20, 20, 10);
            enemy = new Enemy("Enemy AI", 100, 8, 15, 25, 15);
            button1.Enabled = button2.Enabled = button3.Enabled = true;
            textBox1.Clear();
            UpdateUI();
        }
    }
}
