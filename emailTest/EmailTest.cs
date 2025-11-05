using DevExpress.XtraEditors;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace emailTest
{
    public partial class EmailTest : Form
    {
        private cEMail eMail;

        public EmailTest()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // 사용자 컨트롤 타이틀
            ucARsend.StrTitle = "받는이";
            ucARreg.StrTitle = "참조";
            ucARhide.StrTitle = "숨김";
            eMail = new cEMail("ddydwns123@naver.com", "닉네임");

            // 로딩바 초기 상태
            marqueeProgressBarControl1.Visible = false;
            marqueeProgressBarControl1.Properties.MarqueeAnimationSpeed = 10;

            // 폼/그룹박스 리사이즈 시에도 중앙 유지
            this.Resize += (objecT, envertArgs) => { if (marqueeProgressBarControl1.Visible) CenterProgressBar(); };
            groupBox1.Resize += (objectT, envertArgs) => { if (marqueeProgressBarControl1.Visible) CenterProgressBar(); };
        }

        /// <summary>
        /// 메일 보내기
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private async void btnSendMail_Click(object sender, EventArgs e)
        {
            try
            {
                List<string> sendList = ucARsend.LAddress;
                List<string> ccList = ucARreg.LAddress;
                List<string> bccList = ucARhide.LAddress;

                if (sendList == null || sendList.Count == 0)
                {
                    MessageBox.Show("받는이를 하나 이상 입력하세요.");
                    return;
                }

                // 로딩 표시
                await ShowLoading();

                string result = await eMail.SendEMail(tboxSubject.Text, tboxBody.Text, sendList, ccList, bccList);

                MessageBox.Show(result, "메일 전송", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"메일 전송 중 오류가 발생했습니다.\r\n{ex.Message}", "오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                HideLoading();
            }
        }

        /// <summary>
        /// 로딩 시작
        /// </summary>
        private async Task ShowLoading()
        {
            CenterProgressBar();

            btnSendMail.Enabled = false;
            this.UseWaitCursor = true;
            marqueeProgressBarControl1.Visible = true;
            marqueeProgressBarControl1.BringToFront();
            marqueeProgressBarControl1.Properties.Stopped = false;

            marqueeProgressBarControl1.Update();
        }

        /// <summary>
        /// 로딩 끝
        /// </summary>
        private void HideLoading()
        {
            marqueeProgressBarControl1.Properties.Stopped = true;
            marqueeProgressBarControl1.Visible = false;

            btnSendMail.Enabled = true;
            this.UseWaitCursor = false;
        }

        /// <summary>
        /// 로딩 화면중앙
        /// </summary>
        private void CenterProgressBar()
        {
            Control host = marqueeProgressBarControl1.Parent ?? this;
            int x = (host.ClientSize.Width - marqueeProgressBarControl1.Width) / 2;
            int y = (host.ClientSize.Height - marqueeProgressBarControl1.Height) / 2;
            x = Math.Max(0, x);
            y = Math.Max(0, y);
            marqueeProgressBarControl1.Location = new Point(x, y);
        }
    }
}
