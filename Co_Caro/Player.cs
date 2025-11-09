using System;
using System.Collections.Generic;
using System.Linq;
using System.Drawing;
using System.Text;
using System.Threading.Tasks;

namespace Co_Caro
{
    internal class Player
    {
        private string name;
        private Image mark;
        private Image avatar;
        public string Name
        {
            get { return name; }
            set { name = value; }
        }

       
        public Image Mark
        {
            get { return mark; }
            set { mark = value; }
        }

        public Image Avatar
        {
            get{ return avatar; }
            set { avatar = value; }
        }
        public Player(string name, Image mark, Image avatar)
        {
            this.Name = name;
            this.Mark = mark;
            this.avatar = avatar;
        }
    }
}
