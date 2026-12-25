using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Text;
using System.Drawing.Drawing2D;
using System.Text;
using System.Windows.Forms;

namespace EMR_Win
{
    public class ImageChangedEventArgs : EventArgs
    {
        public int PageIndex { get; }
        public int DocTypeID { get; }
        public string Caption { get; }
        public Image Image { get; }

        public ImageChangedEventArgs(int pageIndex, int docTypeID, string caption, Image image)
        {
            PageIndex = pageIndex;
            DocTypeID = docTypeID;
            Caption = caption;
            Image = image;
        }
    }

    public class ImageSlider : Panel
    {
        Timer _autoTimer;
        int _autoTimerInterval;
        Timer _timer;
        int _captionTextLeft = 20;
        int _captionPosX = 20;
        int _pageIndex = 0;

        protected List<Image> _imageList = new List<Image>();
        protected List<int> _docTypeIDList = new List<int>();
        protected List<String> _captionList = new List<String>();
        protected List<Color> _captionBgColor = new List<Color>();

        xButton leftButton;
        xButton rightButton;

        bool autoTimer = false;

        public event EventHandler LeftButtonClicked;
        public event EventHandler RightButtonClicked;
        public event EventHandler<ImageChangedEventArgs> ImageChanged;

        protected virtual void OnImageChanged()
        {
            if (_pageIndex < 0 || _pageIndex >= _imageList.Count) { return; } // ပထမပုံ (Index 0) အပါအဝင် အားလုံးအတွက် အလုပ်လုပ်စေရန် ပြင်ဆင်ခြင်း
            ImageChanged?.Invoke(this,
                new ImageChangedEventArgs(
                    _pageIndex,
                    _docTypeIDList[_pageIndex],
                    _captionList[_pageIndex],
                    _imageList[_pageIndex]));
        }

        public ImageSlider()
        {
            //this.Animation = true;
            this.Animation = false;
            this.CaptionAnimationSpeed = 1; // 50;
            this.CaptionTextLeft = 20;
            this.CaptionHeight = 50;
            this.CaptionBackgrounColor = Color.Black;
            this.CaptionOpacity = 100;

            leftButton = new xButton();
            //leftButton.Visible = false;
            leftButton.Visible = true;
            leftButton.Text = "<";
            leftButton.BackColor = Color.Gainsboro;
            leftButton.ForeColor = Color.DarkSlateGray;
            leftButton.Click += new EventHandler(leftButton_Click);

            rightButton = new xButton();
            //rightButton.Visible = false;
            rightButton.Visible = true;
            rightButton.Text = ">";
            rightButton.BackColor = Color.Gainsboro;
            rightButton.ForeColor = Color.DarkSlateGray;
            rightButton.Click += new EventHandler(rightButton_Click);

            this.Resize += ImageSlider_Resize;

            this.Controls.Add(leftButton);
            this.Controls.Add(rightButton);

            this.DoubleBuffered = true;
        }

        void ImageSlider_Resize(object sender, EventArgs e)
        {
            leftButton.Location = new Point(0, (this.Height / 2) - (leftButton.Height / 2));
            //rightButton.Location = new Point(this.Width - rightButton.Width, (this.Height / 2) - (rightButton.Height / 2));
            rightButton.Location = new Point((this.Width) - rightButton.Width, (this.Height / 2) - (rightButton.Height / 2));
        }

        public void leftButton_Click(object sender, EventArgs e)
        {

            if (_pageIndex > 0)
            {
                --_pageIndex;
            }
            else
            {
                _pageIndex = _imageList.Count - 1;
            }

            if (Animation)
            {
                _captionPosX = this.Width;
                this.DoubleBuffered = true;

                _timer = new Timer();
                _timer.Interval = 500;
                _timer.Tick += new EventHandler(_timer_Tick);
                _timer.Start();
            }
            else
            {
                _captionPosX = _captionTextLeft;
                this.Invalidate();
            }

            LeftButtonClicked?.Invoke(this, EventArgs.Empty);
            // Notify outside forms
            OnImageChanged();
        }

        public void rightButton_Click(object sender, EventArgs e)
        {

            if (_pageIndex < _imageList.Count - 1)
            {
                ++_pageIndex;
            }
            else
            {
                _pageIndex = 0;
            }

            if (Animation)
            {
                _captionPosX = this.Width;
                DoubleBuffered = true;

                _timer = new Timer();
                _timer.Interval = 500;
                _timer.Tick += new EventHandler(_timer_Tick);
                _timer.Start();
            }
            else
            {
                _captionPosX = _captionTextLeft;
                this.Invalidate();
            }

            RightButtonClicked?.Invoke(this, EventArgs.Empty);
            // Notify outside forms
            OnImageChanged();
        }

        void _timer_Tick(object sender, EventArgs e)
        {
            if (_captionPosX >= _captionTextLeft)
            {
                int subtract = CaptionAnimationSpeed;

                int diff = _captionPosX - subtract;

                if (diff < subtract)
                {
                    _captionPosX -= _captionPosX - _captionTextLeft;
                }
                else
                {
                    _captionPosX -= subtract;
                }

                this.Invalidate();
            }
            else
            {
                this.DoubleBuffered = false;
                _timer.Dispose();
            }
        }

        void _autoTimer_Tick(object sender, EventArgs e)
        {
            rightButton_Click(null, null);
        }

        public void StartAutoTimer(int autoTimerInterval)
        {
            _autoTimerInterval = autoTimerInterval;
            _autoTimer = new Timer();
            _autoTimer.Interval = _autoTimerInterval;            
            _autoTimer.Tick += new EventHandler(_autoTimer_Tick);
            _autoTimer.Start();
        }

        public void StopAutoTimer()
        {
            if (_autoTimer != null)
            {
                _autoTimer.Stop();
            }
        }

        public void AddImage(string path)
        {
            Image img = Image.FromFile(path);
            _AddImage(img, 0, "", this.CaptionBackgrounColor);
        }

        public void AddImage(string path,  int docTypeID, String caption)
        {
            Image img = Image.FromFile(path);
            _AddImage(img, docTypeID, caption, this.CaptionBackgrounColor);
        }

        public void AddImage(string path, int docTypeID, String caption, Color captionBackgroundColor)
        {
            Image img = Image.FromFile(path);
            _AddImage(img, docTypeID, caption, captionBackgroundColor);
        }

        public void AddImage(Image img)
        {
            _AddImage(img, 0, "", this.CaptionBackgrounColor);
        }

        public void AddImage(Image img, int docTypeID, String caption)
        {
            _AddImage(img, docTypeID, caption, this.CaptionBackgrounColor);
        }

        public void AddImage(Image img, int docTypeID, String caption, Color captionBackgroundColor)
        {
            _AddImage(img, docTypeID, caption, captionBackgroundColor);
        }

        protected void _AddImage(Image img, int docTypeID, String caption, Color captionBackgroundColor)
        {
            _imageList.Add(img);
            _docTypeIDList.Add(docTypeID);
            _captionList.Add(caption);
            _captionBgColor.Add(captionBackgroundColor);
        }

        public void ClearImages()
        {
            _imageList.Clear();
            _docTypeIDList.Clear();
            _captionList.Clear();
            _captionBgColor.Clear();

            _pageIndex = 0;

            Invalidate();
        }

        public void ShowImage(int index)
        {
            if (index < 0 || index >= _imageList.Count)
                return;

            _pageIndex = index;
            _captionPosX = _captionTextLeft;

            Invalidate();

            OnImageChanged();
        }

        public int PhotoIndex
        {
            get
            {
                return _pageIndex;
            }
            set
            {
                if (value >= 0 && value < _imageList.Count)
                {
                    _pageIndex = value;
                    _captionPosX = _captionTextLeft;
                    Invalidate();

                    OnImageChanged();
                }
            }
        }

        public int CurrentIndex
        {
            get { return _pageIndex; }
        }

        public Image CurrentImage
        {
            set;
            get;
        }

        public int CaptionHeight
        {
            set;
            get;
        }

        public int CaptionTextLeft
        {
            set
            {
                _captionPosX = value;
                _captionTextLeft = value;
            }
            get
            {
                return _captionTextLeft;
            }
        }

        public Color CaptionBackgrounColor
        {
            set;
            get;
        }

        public int CaptionOpacity
        {
            set;
            get;
        }

        public string CurrentCaption
        {
            set;
            get;
        }

        public int CaptionAnimationSpeed
        {
            set;
            get;
        }

        public bool Animation
        {
            set;
            get;
        }

        public xButton LeftButton
        {
            get
            {
                return leftButton;
            }
        }

        public xButton RightButton
        {
            get
            {
                return rightButton;
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            Graphics g = e.Graphics;
            try
            {
                Color captionBgColor = Color.FromArgb(CaptionOpacity, _captionBgColor[_pageIndex].R, _captionBgColor[_pageIndex].G, _captionBgColor[_pageIndex].B);

                // ပုံကို အချိုးအစားမပျက်စေဘဲ အလယ်တည့်တည့်တွင် ချိန်ညှိ၍ ဆွဲခြင်း
                Image img = _imageList[_pageIndex];
                float scale = Math.Min((float)this.Width / img.Width, (float)this.Height / img.Height);
                int drawWidth = (int)(img.Width * scale);
                int drawHeight = (int)(img.Height * scale);
                int drawX = (this.Width - drawWidth) / 2;
                int drawY = (this.Height - drawHeight) / 2;

                g.DrawImage(img, drawX, drawY, drawWidth, drawHeight);

                // Caption နောက်ခံအရောင်ချယ်ခြင်း
                g.FillRectangle(new SolidBrush(captionBgColor), new Rectangle(0, this.Height - this.CaptionHeight, this.Width, this.Height));

                string caption = _captionList[_pageIndex];
                CurrentCaption = caption;

                CurrentImage = _imageList[_pageIndex];

                // PhotoIndex = _pageIndex; // ဤနေရာတွင် Comment ပိတ်ထားသည်ကို အတိုင်းထားပါ

                Font uFont = new System.Drawing.Font("Pyidaungsu", 18, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));

                SizeF fontSize = g.MeasureString(_captionList[_pageIndex], uFont);
                g.DrawString(_captionList[_pageIndex], uFont, new SolidBrush(this.ForeColor), _captionPosX, this.Height - 10 - (int)(this.CaptionHeight - (fontSize.Height / 2)));
            }
            catch { }
        }

        public class xButton : Button
        {

            public xButton()
            {
                this.BackColor = Color.Black;
                this.Height = 50;
                this.Width = 50;
            }

            protected override void OnPaint(PaintEventArgs pevent)
            {
                Graphics g = pevent.Graphics;
                Rectangle area = new Rectangle(0, 0, this.Width, this.Height);

                g.FillRectangle(new SolidBrush(this.BackColor), area);
                SizeF fontSize = g.MeasureString(this.Text, this.Font);
                g.DrawString(this.Text, this.Font, new SolidBrush(this.ForeColor), (this.Width - fontSize.Width) / 2, (this.Height - fontSize.Height) / 2);
            }
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // ImageSlider
            // 
            this.Font = new System.Drawing.Font("Pyidaungsu", 18, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ResumeLayout(false);

        }
    }
}