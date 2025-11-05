
namespace emailTest
{
    partial class ucAddressReg
    {
        /// <summary> 
        /// 필수 디자이너 변수입니다.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// 사용 중인 모든 리소스를 정리합니다.
        /// </summary>
        /// <param name="disposing">관리되는 리소스를 삭제해야 하면 true이고, 그렇지 않으면 false입니다.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region 구성 요소 디자이너에서 생성한 코드

        /// <summary> 
        /// 디자이너 지원에 필요한 메서드입니다. 
        /// 이 메서드의 내용을 코드 편집기로 수정하지 마세요.
        /// </summary>
        private void InitializeComponent()
        {
            this.lboxAddress = new System.Windows.Forms.ListBox();
            this.tboxAddress = new System.Windows.Forms.TextBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.gboxMain = new System.Windows.Forms.GroupBox();
            this.gboxMain.SuspendLayout();
            this.SuspendLayout();
            // 
            // lboxAddress
            // 
            this.lboxAddress.FormattingEnabled = true;
            this.lboxAddress.ItemHeight = 15;
            this.lboxAddress.Location = new System.Drawing.Point(4, 55);
            this.lboxAddress.Name = "lboxAddress";
            this.lboxAddress.Size = new System.Drawing.Size(239, 79);
            this.lboxAddress.TabIndex = 0;
            this.lboxAddress.KeyDown += new System.Windows.Forms.KeyEventHandler(this.lboxAddress_KeyDown);
            this.lboxAddress.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.lboxAddress_MouseDoubleClick);
            // 
            // tboxAddress
            // 
            this.tboxAddress.Location = new System.Drawing.Point(6, 24);
            this.tboxAddress.Name = "tboxAddress";
            this.tboxAddress.Size = new System.Drawing.Size(171, 25);
            this.tboxAddress.TabIndex = 1;
            this.tboxAddress.KeyDown += new System.Windows.Forms.KeyEventHandler(this.tboxAddress_KeyDown);
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(183, 26);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(63, 23);
            this.btnAdd.TabIndex = 2;
            this.btnAdd.Text = "add";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // gboxMain
            // 
            this.gboxMain.Controls.Add(this.tboxAddress);
            this.gboxMain.Controls.Add(this.lboxAddress);
            this.gboxMain.Controls.Add(this.btnAdd);
            this.gboxMain.Location = new System.Drawing.Point(0, 3);
            this.gboxMain.Name = "gboxMain";
            this.gboxMain.Size = new System.Drawing.Size(252, 141);
            this.gboxMain.TabIndex = 4;
            this.gboxMain.TabStop = false;
            this.gboxMain.Text = "groupBox1";
            // 
            // ucAddressReg
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Transparent;
            this.Controls.Add(this.gboxMain);
            this.Name = "ucAddressReg";
            this.Size = new System.Drawing.Size(258, 148);
            this.gboxMain.ResumeLayout(false);
            this.gboxMain.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ListBox lboxAddress;
        private System.Windows.Forms.TextBox tboxAddress;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.GroupBox gboxMain;
    }
}
