using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace EMR_Win.UI
{
    public partial class Photo_Viewer : Form
    {
        string tblName="PD_Photo_Tmp";

        public Photo_Viewer()
        {
            InitializeComponent();
        }

        public Photo_Viewer(int DocID, int DocTypeID, int PhotoIndex)
        {
            InitializeComponent();
            txtDocID.Text = DocID.ToString();
            txtDocTypeID.Text = DocTypeID.ToString();
            txtPhotoIndex.Text = PhotoIndex.ToString();
            switch (DocTypeID)
            {
                case 100:
                    tblName = "PD_Photo_Gastroscopy_Tmp";
                    break;

                case 101:
                    tblName = "PD_Photo_Colonoscopy_Tmp";
                    break;

                case 102:
                    tblName = "PD_Photo_ERCP_Tmp";
                    break;

                case 103:
                    tblName = "PD_Photo_DBE_Tmp";
                    break;

                case 104:
                    tblName = "PD_Photo_EUS_Tmp";
                    break;

                case 106:
                    tblName = "PD_Photo_MedicalDischargeRecord_Tmp";
                    break;

                default:
                    break;
            }
        }

        private void Photo_Viewer_Load(object sender, EventArgs e)
        {
            Default_Load();
        }

        private void Default_Load()
        {
            /** Create instance of ImageSlider **/

            imageSliderPhoto.CaptionOpacity = 200;

            LoadImagesFromDatabase();
            //imageSliderPhoto.AddImage(Application.StartupPath + "\\Images\\Wallpapers\\Golf-Club-Wallpaper-2.jpg", "The first step.", Color.Gold);
            //imageSliderPhoto.AddImage(Application.StartupPath + "\\Images\\Wallpapers\\Golf-Club-Wallpaper-3.jpg", "What an amazing playground.", Color.LimeGreen);
            //imageSliderPhoto.AddImage(Application.StartupPath + "\\Images\\Wallpapers\\Golf-Club-Wallpaper-1.jpg", "So... which round are you in?", Color.Orange);
            //imageSliderPhoto.AddImage(Application.StartupPath + "\\Images\\Wallpapers\\Golf-Club-Wallpaper-2.jpg", "Will you be scoring in top list?", Color.Gray);
            //imageSliderPhoto.AddImage(Application.StartupPath + "\\Images\\Wallpapers\\Golf-Club-Wallpaper-3.jpg", "Must be a greater view from up there.");
            //imageSliderPhoto.AddImage(Application.StartupPath + "\\Images\\Wallpapers\\Golf-Club-Wallpaper-1.jpg", "This sport is for gentlemen.", Color.Navy);
            //imageSliderPhoto.AddImage(Image.FromFile(Application.StartupPath + "\\Images\\Wallpapers\\Golf-Club-Wallpaper-2.jpg"), "You can't go wrong with timing.", Color.LightSkyBlue);

            txtInterval.Text = "0";

            int pIndex = Convert.ToInt32(txtPhotoIndex.Text);
            int i = 0;
            while (i < pIndex)
            {
                imageSliderPhoto.rightButton_Click(null, null);
                i++;
            }
        }

        private void LoadImagesFromDatabase()
        {
            // 1. Initialize components
            //ImageList myImageList = new ImageList();
            //myImageList.ImageSize = new Size(64, 64); // Customize size
            //myImageList.ColorDepth = ColorDepth.Depth32Bit;

            // 2. Fetch from Database
            string connectionString = UtilitySql.Sql_CnnStr;
            string query = "SELECT PhotoID, DocID, Description, Photo FROM " + tblName + " Where DocID=" + txtDocID.Text + " And UserID=" + UtilitySystem.Sys_UserID;

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    try
                    {
                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            int imageIndex = 0;
                            int iDocTypeID = 0;

                            while (reader.Read())
                            {
                                string name = reader["Description"].ToString();

                                // Check if the image cell is not null
                                if (reader["Photo"] != DBNull.Value)
                                {
                                    iDocTypeID = Convert.ToInt32(reader["DocTypeID"].ToString());
                                    byte[] imageBytes = (byte[])reader["Photo"];

                                    // Convert byte array to Image object
                                    using (MemoryStream ms = new MemoryStream(imageBytes))
                                    {
                                        Image img = Image.FromStream(ms);
                                        imageSliderPhoto.AddImage(img, iDocTypeID, name, Color.Maroon);
                                    }

                                    // 3. Add item to ListView referencing the current image index
                                    //ListViewItem item = new ListViewItem(name, imageIndex);
                                    //lstPhoto.Items.Add(item);

                                    imageIndex++; // Increment index for the next photo
                                }
                            }
                        }

                        string strFCount = UtilitySql.fExecSql("Select Count(*) From PD_Photo_Gastroscopy_Tmp Where DocID=" + txtDocID.Text + " And UserID=" + UtilitySystem.Sys_UserID);
                        //this.lbFileCount.Text = strFCount + " file(s) selected.";
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error loading images: " + ex.Message);
                    }
                }
            }
        }
    }
}
