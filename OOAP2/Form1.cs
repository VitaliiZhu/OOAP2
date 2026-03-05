using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OOAP2
{
    public partial class Form1 : Form
    {
        private List<Facade> _currentOrderItems = new List<Facade>();
        private IFacadeFactory _selectedFactory;

        public Form1()
        {
            InitializeComponent();
            SetupInterface();
        }

        private void SetupInterface()
        {
            // Налаштування ComboBox для матеріалів
            cmbMaterial.Items.AddRange(new string[] { "Плівкові", "Фарбовані", "Пластикові" });
            cmbMaterial.SelectedIndex = 0;

            // Налаштування ComboBox для типу фасаду
            cmbType.Items.AddRange(new string[] { "Суцільний", "Вітрина" });
            cmbType.SelectedIndex = 0;

            this.Text = "Калькулятор меблевих фасадів";
        }
        private void Form1_Load()
        {

        }
        private void UpdateFactory()
        {
            switch (cmbMaterial.SelectedIndex)
            {
                case 0:
                    _selectedFactory = new FilmFactory();
                    break;
                case 1:
                    _selectedFactory = new PaintedFactory();
                    break;
                case 2:
                    _selectedFactory = new PlasticFactory();
                    break;
                default:
                    _selectedFactory = new FilmFactory();
                    break;
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            UpdateFactory();

            double w = (double)numWidth.Value;
            double h = (double)numHeight.Value;

            Facade newFacade;
            if (cmbType.SelectedIndex == 0)
                newFacade = _selectedFactory.CreateSolid(w, h);
            else
                newFacade = _selectedFactory.CreateGlass(w, h);

            _currentOrderItems.Add(newFacade);
            UpdateUI();
        }

        private void UpdateUI()
        {
            lstOrder.Items.Clear();
            double total = 0;

            foreach (var item in _currentOrderItems)
            {
                lstOrder.Items.Add($"{item.MaterialName} {item.TypeName}: {item.Width}x{item.Height}м | {item.GetCost():F2} грн.");
                total += item.GetCost();
            }

            lblTotal.Text = $"Загальна сума: {total:F2} грн.";

            // Забороняємо змінювати матеріал після початку замовлення (згідно з умовою)
            cmbMaterial.Enabled = (_currentOrderItems.Count == 0);
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            _currentOrderItems.Clear();
            cmbMaterial.Enabled = true;
            UpdateUI();
        }
    }
}
