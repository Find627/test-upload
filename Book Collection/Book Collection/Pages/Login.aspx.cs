using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.IO;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Book_Collection.Pages
{
    public partial class Login : System.Web.UI.Page
    {
        protected void btnLogin_Click(object sender, EventArgs e)
        {
             string username = txtUsername.Text.Trim();
            string password = txtpassword.Text.Trim();

            if (username == "admin" && password == "123456")
            {
                FormsAuthentication.RedirectFromLoginPage(username, false);
            }
            else 
            {
                lblError.Text = "用户名或密码错误";
                lblError.ForeColor = System.Drawing.Color.Red;
            }
        }

        protected void btnSubmit_Click(object sender, EventArgs e) 
        {

        }

        protected void chkIsBorrowed_CheckedChanged(object sender, EventArgs e)
        {
            Response.Write(chkBorrowed.Checked ? "已借阅" : "未借阅");
        }

        protected void btnConfirm_Click(object sender, EventArgs e)
        {
            if(rb7Days.Checked)
            Response.Write( "借阅七天");
            if(rb14Days.Checked)
            Response.Write("借阅十四天");
        }

        protected void btnUpload_Click(object sender,EventArgs e) 
        {
            if (fileCover.HasFile)
            {
                string fileName = Path.GetFileName(fileCover.FileName); //获取文件名
                string uploadFolder = Server.MapPath("~/Uploads/");     //获取上传文件夹的物理路径
                Directory.CreateDirectory(uploadFolder);

                string savePath = Path.Combine(uploadFolder, fileName); //combine安全拼接
                fileCover.SaveAs(savePath);
                Response.Write("文件上传成功，保存路径为：" + savePath);
            }
            else 
            {
                Response.Write("请选择要上传的文件");
            }
        }

        protected void btnOk_Click(object sender, EventArgs e)
        {
            Response.Write("点了普通按钮");
        }
        protected void btnDel_Click(object sender, EventArgs e)
        {
            Response.Write("点了删除按钮");
        }
    }
}