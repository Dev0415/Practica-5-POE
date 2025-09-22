namespace Tarea_5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.IsMdiContainer = true;

        }
        private void Form1_Load(object sender, EventArgs e)
        {
            this.Text = "Tarea 5 - Programación III";
        }

        private void abToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            Form2 formulariosecundario = new Form2();
            formulariosecundario.MdiParent = this;
            formulariosecundario.Show();
        }

        private void toolStripMenuItem2_Click(object sender, EventArgs e)
        {
            Form3 formulariosecundario2 = new Form3();
            formulariosecundario2.MdiParent = this;
            formulariosecundario2.Show();
        }
    }
}
