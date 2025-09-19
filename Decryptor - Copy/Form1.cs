using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Web.Caching;
using System.Windows.Forms;

namespace Decryptor
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void guna2TextBox1_TextChanged(object sender, EventArgs e)
        {

        }
        private static Dictionary<string, string> cache = new Dictionary<string, string>();

        public static string DecryptString(string input, int key)
        {
            if (Assembly.GetExecutingAssembly() != Assembly.GetCallingAssembly())
                return null;

            if (cache.ContainsKey(input))
                return cache[input];

            StringBuilder sb = new StringBuilder();
            foreach (char c in input)
                sb.Append((char)(c ^ key));

            string result = sb.ToString();
            cache[input] = result;

            return result;
        }
 

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            this.guna2TextBox2.Text = DecryptString(
     this.guna2TextBox1.Text,
     int.TryParse(this.guna2TextBox3.Text, out var result) ? result : 0
 );

        }

        private void guna2TextBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void guna2TextBox3_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
