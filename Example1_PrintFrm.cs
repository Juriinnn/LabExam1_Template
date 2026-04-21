using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Timajo_IT202NS_LabExam1_Midterm
{
    public partial class Example1_PrintFrm : Form
    {
        public Example1_PrintFrm()
        {
            InitializeComponent();
            printdisplaylistbox.Items.AddRange(printdisplaylistbox.Items);
        }
    }
}
