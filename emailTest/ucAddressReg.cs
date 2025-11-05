using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace emailTest
{
    public partial class ucAddressReg : UserControl
    {
        // 외부로 Listbox 내용을 전달하기 위해 추가
        public List<string> LAddress
        {
            get => lboxAddress.Items.Cast<String>().ToList();
            // set => _lAddress = value; 
        }

        public string StrTitle { 
            //get => strTitle; 
            set => gboxMain.Text = value; 
        }

        
        public ucAddressReg()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Add Button 선택 시 List Box에 Mial 주소 등록 (주소 등록 시 정규식 체크 해서 메일 주소 인지 확인)
        /// </summary>
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if(EmailFormatCheck(tboxAddress.Text))   
            {
                if (LAddress != null && LAddress.Contains(tboxAddress.Text))
                {
                    MessageBox.Show("이미 등록 되어 있는 주소 입니다.");
                    return;
                }

                lboxAddress.Items.Add(tboxAddress.Text);
                tboxAddress.Text = "";
            }
            else
            {
                MessageBox.Show("입력 값이 메일 형식이 아닙니다.");
            }
        }

        /// <summary>
        /// Mouse Double Click 시 Mail 주소 삭제
        /// </summary>
        private void lboxAddress_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            int iRow = lboxAddress.SelectedIndex;
            if (iRow != -1)
            {
                lboxAddress.Items.RemoveAt(iRow);
            }
        }


        /// <summary>
        /// Mail 주소 형식인지 정규식 체크
        /// </summary>
        /// <param name="strcheckMailAddress"></param>
        /// <returns></returns>
        private bool EmailFormatCheck(string strcheckMailAddress)
        {

            string regExp = @"[a-zA-Z0-9!#$%&'*+/=?^_`{|}~-]+(?:\.[a-zA-Z0-9!#$%&'*+/=?^_`{|}~-]+)*@(?:[a-zA-Z0-9](?:[a-zA-Z0-9-]*[a-zA-Z0-9])?\.)+[a-zA-Z0-9](?:[a-zA-Z0-9-]*[a-zA-Z0-9])?";  // 이메일 정규식 체크 
            Regex regex = new Regex(regExp);

            if (regex.IsMatch(strcheckMailAddress))
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        private void tboxAddress_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnAdd_Click(sender, e);
            }
        }

        private void lboxAddress_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Delete)
            {
                lboxAddress_MouseDoubleClick(sender, null);
            }
        }
    }
}
