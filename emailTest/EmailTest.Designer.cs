
namespace emailTest
{
    partial class EmailTest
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

        #region Windows Form 디자이너에서 생성한 코드

        /// <summary>
        /// 디자이너 지원에 필요한 메서드입니다. 
        /// 이 메서드의 내용을 코드 편집기로 수정하지 마세요.
        /// </summary>
        private void InitializeComponent()
        {
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.marqueeProgressBarControl1 = new DevExpress.XtraEditors.MarqueeProgressBarControl();
            this.tboxBody = new System.Windows.Forms.TextBox();
            this.tboxSubject = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.btnSendMail = new System.Windows.Forms.Button();
            this.arcScaleRangeBarComponent1 = new DevExpress.XtraGauges.Win.Gauges.Circular.ArcScaleRangeBarComponent();
            this.ucARhide = new emailTest.ucAddressReg();
            this.ucARreg = new emailTest.ucAddressReg();
            this.ucARsend = new emailTest.ucAddressReg();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.marqueeProgressBarControl1.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.arcScaleRangeBarComponent1)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.marqueeProgressBarControl1);
            this.groupBox1.Controls.Add(this.tboxBody);
            this.groupBox1.Controls.Add(this.tboxSubject);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Location = new System.Drawing.Point(13, 12);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox1.Size = new System.Drawing.Size(544, 510);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Mail";
            // 
            // marqueeProgressBarControl1
            // 
            this.marqueeProgressBarControl1.EditValue = 0;
            this.marqueeProgressBarControl1.Location = new System.Drawing.Point(224, 192);
            this.marqueeProgressBarControl1.Name = "marqueeProgressBarControl1";
            this.marqueeProgressBarControl1.Size = new System.Drawing.Size(125, 22);
            this.marqueeProgressBarControl1.TabIndex = 5;
            // 
            // tboxBody
            // 
            this.tboxBody.Location = new System.Drawing.Point(80, 56);
            this.tboxBody.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tboxBody.Multiline = true;
            this.tboxBody.Name = "tboxBody";
            this.tboxBody.Size = new System.Drawing.Size(445, 440);
            this.tboxBody.TabIndex = 3;
            // 
            // tboxSubject
            // 
            this.tboxSubject.Location = new System.Drawing.Point(80, 25);
            this.tboxSubject.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tboxSubject.Name = "tboxSubject";
            this.tboxSubject.Size = new System.Drawing.Size(445, 25);
            this.tboxSubject.TabIndex = 2;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(29, 59);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(42, 15);
            this.label2.TabIndex = 1;
            this.label2.Text = "내용";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(15, 29);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(56, 15);
            this.label1.TabIndex = 0;
            this.label1.Text = "제목";
            // 
            // btnSendMail
            // 
            this.btnSendMail.Location = new System.Drawing.Point(563, 25);
            this.btnSendMail.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnSendMail.Name = "btnSendMail";
            this.btnSendMail.Size = new System.Drawing.Size(258, 36);
            this.btnSendMail.TabIndex = 4;
            this.btnSendMail.Text = "Mail Send";
            this.btnSendMail.UseVisualStyleBackColor = true;
            this.btnSendMail.Click += new System.EventHandler(this.btnSendMail_Click);
            // 
            // arcScaleRangeBarComponent1
            // 
            this.arcScaleRangeBarComponent1.Name = "circularGauge3_RangeBar2";
            this.arcScaleRangeBarComponent1.RoundedCaps = true;
            this.arcScaleRangeBarComponent1.ShowBackground = true;
            this.arcScaleRangeBarComponent1.StartOffset = 79F;
            this.arcScaleRangeBarComponent1.ZOrder = -10;
            // 
            // ucARhide
            // 
            this.ucARhide.BackColor = System.Drawing.Color.Transparent;
            this.ucARhide.Location = new System.Drawing.Point(563, 375);
            this.ucARhide.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.ucARhide.Name = "ucARhide";
            this.ucARhide.Size = new System.Drawing.Size(258, 148);
            this.ucARhide.TabIndex = 3;
            // 
            // ucARreg
            // 
            this.ucARreg.BackColor = System.Drawing.Color.Transparent;
            this.ucARreg.Location = new System.Drawing.Point(563, 221);
            this.ucARreg.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.ucARreg.Name = "ucARreg";
            this.ucARreg.Size = new System.Drawing.Size(258, 148);
            this.ucARreg.TabIndex = 2;
            // 
            // ucARsend
            // 
            this.ucARsend.BackColor = System.Drawing.Color.Transparent;
            this.ucARsend.Location = new System.Drawing.Point(563, 68);
            this.ucARsend.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.ucARsend.Name = "ucARsend";
            this.ucARsend.Size = new System.Drawing.Size(258, 148);
            this.ucARsend.TabIndex = 1;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(834, 529);
            this.Controls.Add(this.btnSendMail);
            this.Controls.Add(this.ucARhide);
            this.Controls.Add(this.ucARreg);
            this.Controls.Add(this.ucARsend);
            this.Controls.Add(this.groupBox1);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.marqueeProgressBarControl1.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.arcScaleRangeBarComponent1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox tboxBody;
        private System.Windows.Forms.TextBox tboxSubject;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private ucAddressReg ucARsend;
        private ucAddressReg ucARreg;
        private ucAddressReg ucARhide;
        private System.Windows.Forms.Button btnSendMail;
        private DevExpress.XtraGauges.Win.Gauges.Circular.ArcScaleRangeBarComponent arcScaleRangeBarComponent1;
        private DevExpress.XtraEditors.MarqueeProgressBarControl marqueeProgressBarControl1;
    }
}

