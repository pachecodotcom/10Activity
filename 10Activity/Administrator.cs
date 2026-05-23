using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace UserNamespace
{
    public class Administrator : User
    {
        private string admin_name;

        public Administrator(string name, string id, string pass) : base(id, pass)
        {
            this.admin_name = name;
        }

        public string AdminName
        {
            get { return this.admin_name; }
        }

        public override void updatePassword(string newPassword)
        {
            base.updatePassword(newPassword);
        }

        public void updateAdminName(string name)
        {
            this.admin_name = name;
        }
    }
}
