using RetailPOSSystem.UI.Helpers;
using RetailPOSSystem.UI.Models;
using RetailPOSSystem.UI.Repositories;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RetailPOSSystem.UI.Forms.AdminPanelUserController
{
    public partial class StoreInfoController : UserControl
    {
        public StoreInfoController()
        {
            InitializeComponent();
        }

        private void guna2Panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void StoreInfoController_Load(object sender, EventArgs e)
        {
            LoadStoreInfo();
            SetEditMode(false); // Start in read-only mode
        }
        private void LoadStoreInfo()
        {
            StoreInfoRepository repo = new StoreInfoRepository();
            _originalStoreInfo = repo.GetStoreName(); // Fetch store info once

            if (_originalStoreInfo != null)
            {
                txtStoreID.Text = _originalStoreInfo.StoreID.ToString();
                txtStoreName.Text = _originalStoreInfo.StoreName;
                txtStoreAddress.Text = _originalStoreInfo.StoreAddress;
                txtContactNumber.Text = _originalStoreInfo.ContactNumber;
                txtEmail.Text = _originalStoreInfo.Email;
                txtAdditionalInfo.Text = _originalStoreInfo.AdditionalInfo;
            }
        }
        private void SetEditMode(bool editable)
        {
            // StoreID remains read-only
            txtStoreID.ReadOnly = true;

            // Set other controls
            txtStoreName.ReadOnly = !editable;
            txtStoreAddress.ReadOnly = !editable;
            txtContactNumber.ReadOnly = !editable;
            txtEmail.ReadOnly = !editable;
            txtAdditionalInfo.ReadOnly = !editable;

            btnSave.Enabled = editable; // Enable Save button only in edit mode
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // Validate inputs
            if (!ValidationHelper.IsValidString(txtStoreName.Text))
            {
                MessageBox.Show("Please enter a valid store name.");
                return;
            }

            if (!ValidationHelper.IsValidString(txtStoreAddress.Text))
            {
                MessageBox.Show("Please enter a valid store address.");
                return;
            }

            if (!ValidationHelper.IsValidString(txtContactNumber.Text))
            {
                MessageBox.Show("Please enter a valid contact number.");
                return;
            }

            // Optionally validate the email format
            if (!ValidationHelper.IsValidEmail(txtEmail.Text))
            {
                MessageBox.Show("Please enter a valid email address.");
                return;
            }

            // Create the updated store information
            StoreInfoModel updatedStoreInfo = new StoreInfoModel
            {
                StoreID = _originalStoreInfo.StoreID, // Use the original StoreID
                StoreName = txtStoreName.Text,
                StoreAddress = txtStoreAddress.Text,
                ContactNumber = txtContactNumber.Text,
                Email = txtEmail.Text,
                AdditionalInfo = txtAdditionalInfo.Text
            };

            // Update store information in database
            StoreInfoRepository repo = new StoreInfoRepository();
            if (repo.UpdateStoreInfo(updatedStoreInfo))
            {
                MessageBox.Show("Store information updated successfully.");
                _originalStoreInfo = updatedStoreInfo; // Update the original data
                SetEditMode(false); // Turn off edit mode
                LoadStoreInfo(); // Refresh the displayed information
            }
            else
            {
                MessageBox.Show("Error updating store information.");
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            SetEditMode(true);
        }

        private StoreInfoModel _originalStoreInfo;
        private void btnCancel_Click(object sender, EventArgs e)
        {
            // Restore the original values
            if (_originalStoreInfo != null)
            {
                txtStoreName.Text = _originalStoreInfo.StoreName;
                txtStoreAddress.Text = _originalStoreInfo.StoreAddress;
                txtContactNumber.Text = _originalStoreInfo.ContactNumber;
                txtEmail.Text = _originalStoreInfo.Email;
                txtAdditionalInfo.Text = _originalStoreInfo.AdditionalInfo;
            }

            SetEditMode(false); // Turn off edit mode
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void txtAdditionalInfo_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
