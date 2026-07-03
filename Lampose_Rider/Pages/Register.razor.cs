using Blazored.LocalStorage;
using Blazored.Toast.Services;
using Lampose_Rider.Models;
using Lampose_Rider.Services;
using Lampose_Rider.Utilities;
using Microsoft.AspNetCore.Components;
using System.Collections.Generic;
using Microsoft.AspNetCore.Components.Forms;

namespace Lampose_Rider.Pages
{
    public partial class Register
    {

        LoginViewModels loginViewModels = new LoginViewModels();
        public List<MFViewModels> VehicleData = new List<MFViewModels>();
        public List<UserMasterViewModels> GridData = new List<UserMasterViewModels>();
        UserMasterViewModels UserVM = new UserMasterViewModels();
        RiderViewModels RiderVm = new RiderViewModels();
        [Inject] ILocalStorageService localStorage { get; set; }
        //public List<MFViewModels> Genderdata = new List<MFViewModels>();
        [Inject] public IToastService ToastService { get; set; } = default!;

        [Inject] ILoginServices LoginServices { get; set; }
        [Inject] NavigationManager NavigationManager { get; set; }
        [Inject] IRiderServices RiderServices { get; set; }
        [Inject] IFirebaseStorageService FirebaseStorageService { get; set; }
        [Parameter] public string PUserId { get; set; }
        [Parameter] public string PRiderId { get; set; }
        public int USER_ID ;
        public int Rider_Id ;
        public int User_Type_Id ;
       
       
        protected override async Task OnInitializedAsync()
        {

            USER_ID = Convert.ToInt32(EncodeAndDecode.DecodeFrom64(PUserId));
            Rider_Id = Convert.ToInt32(EncodeAndDecode.DecodeFrom64(PRiderId));
            if(Rider_Id != 0)
            {
                await Get_RiderMaster_ById(0, USER_ID);
            }
         
            await GetUser_ById(USER_ID);
            await VehicleList();

        }

        public async Task Get_RiderMaster_ById( int Rider_Id = 0,int UserId = 0)
        {
            var result = await RiderServices .Get_RiderMaster_ById(  Rider_Id, UserId);

            if (result != null)
            {
                RiderVm = result;
                AadhaarFrontPreview = RiderVm.aadhar_image;
                AadhaarBackPreview = RiderVm.aadhar_back_image;
                DlFrontPreview = RiderVm.license_image;
                DlBackPreview = RiderVm.license_back_image;
                PanFrontPreview =  RiderVm.pan_image;
                PanBackPreview = RiderVm.pan_back_image;
                SelfiePreview =  RiderVm.profile_image;
                foreach (var doc in _docs)
                {
                    if (doc.Type == "AADHAAR" &&!string.IsNullOrEmpty(RiderVm.aadhar_image))
                    {
                        doc.Uploaded = true;
                    }
                    if (doc.Type == "DL" && !string.IsNullOrEmpty( RiderVm.license_image))
                    {
                        doc.Uploaded = true;
                    }
                    if (doc.Type == "PAN" &&!string.IsNullOrEmpty( RiderVm.pan_image))
                    {
                        doc.Uploaded = true;
                    }
                    if (doc.Type == "SELFIE" &&!string.IsNullOrEmpty( RiderVm.profile_image))
                    {
                        doc.Uploaded = true;
                    }
                }
            }

            StateHasChanged();
        }

        //public async Task Get_RiderMaster_ById(int Rider_Id = 0, int UserId = 0)
        //{
        //    var result =
        //        await RiderServices.Get_RiderMaster_ById(Rider_Id, UserId);

        //    if (result != null)
        //    {
        //        RiderVm = result;
        //    }

        //    StateHasChanged();
        //}



        public async Task GetUser_ById(int USER_ID)
        {

            var result = await LoginServices.GetUser_ById(USER_ID);
            if (result != null)
            {
                UserVM = result;
            }

        }

     
      
        public string VehicleType { get; set; }

        public async Task VehicleList()
        {
            VehicleData = new List<MFViewModels>();

            var result = await LoginServices.GET_VEHICLE_TYPE_LIST();

            if (result != null)
            {
                VehicleData = result.ToList();
            }

            StateHasChanged();
        }
        void SelectVehicle(int id)
        {
            RiderVm.VehicleType = id;
        }
        //public async Task GenderList()
        //{
        //    Genderdata = new List<MFViewModels>();

        //    var result = await LoginServices.GET_GENDER_LIST();

        //    if (result != null)
        //    {
        //        Genderdata = result.ToList();
        //    }

        //    StateHasChanged();
        //}
        //public async Task RiderSave()
        //{

        //    // ✅ 1. Save User
        //    var user = new UserMasterViewModels
        //    {
        //        UserID = USER_ID,
        //        User_Type_Id = User_Type_Id,
        //        FirstName = UserVM.FirstName ?? "",
        //        LastName = UserVM.LastName ?? "",
        //        PhoneNumber = UserVM.PhoneNumber ?? "",
        //        Email = UserVM.Email ?? "",
        //        DateOfBirth = DateTime.Today,
        //        UserName = UserVM.UserName,
        //        Password = UserVM.Password ?? "",
        //        ProfileImage = UserVM.ProfileImage ?? "",
        //        Gender = UserVM.Gender ?? "",
        //        LoginTime = UserVM.LoginTime,
        //        IsEmailVerified = UserVM.IsEmailVerified,
        //        IsPhoneVerified = UserVM.IsPhoneVerified
        //    };

        //    var userResult = await LoginServices.AddUpdateUser_MASTER(user);

        //    // 👉 IMPORTANT: Get UserID (based on your API response)
        //    //var userId = userResult?.UserID ?? USER_ID;

        //    // ✅ 2. Save Rider
        //    var rider = new RiderViewModels
        //    {
        //        Rider_Id = RiderVm.Rider_Id,
        //        UserId = USER_ID, // 🔥 Link with saved user
        //        ZoneId = RiderVm.ZoneId,
        //        VehicleType = RiderVm.VehicleType,
        //        VehicleNumber = RiderVm.VehicleNumber,
        //        DrivingLicenseNo = RiderVm.DrivingLicenseNo,
        //        LicenseEpireDate = RiderVm.LicenseEpireDate ?? DateTime.Now,
        //        AadhaarNumber = RiderVm.AadhaarNumber,
        //        PanNumber = RiderVm.PanNumber,
        //        CurrentLatitude = RiderVm.CurrentLatitude,
        //        CurrentLongitude = RiderVm.CurrentLongitude,
        //        is_Available = RiderVm.is_Available,
        //        ApprovalStatus = RiderVm.ApprovalStatus,
        //        AverageRating = RiderVm.AverageRating,
        //        TotalRatings = RiderVm.TotalRatings,
        //        TotalDeliveries = RiderVm.TotalDeliveries,
        //        TotalEarnings = RiderVm.TotalEarnings,
        //        aadhar_image = RiderVm.aadhar_image ?? "",
        //        profile_image = RiderVm.profile_image ?? "",
        //        license_image = RiderVm.license_image ?? "",
        //        is_verified = RiderVm.is_verified,
        //        is_submit = RiderVm.is_submit,
        //        WhatsAPP_Number = RiderVm.WhatsAPP_Number ?? "",
        //        PhoneNumber = RiderVm.PhoneNumber ?? "",
        //        Email = RiderVm.Email ?? "",
        //        AddressLine1 = RiderVm.AddressLine1 ?? "",
        //        AddressLine2 = RiderVm.AddressLine2 ?? "",
        //        City = RiderVm.City ?? "",
        //        State = RiderVm.State ?? "",
        //        PinCode = RiderVm.PinCode ?? "",
        //        Latitude = RiderVm.Latitude,
        //        Longitude = RiderVm.Longitude
        //    };

        //    var riderResult = await RiderServices.ADDUPDATE_RIDER_MASTER(rider);

        //    NavigationManager.NavigateTo("/dashboard");
        //    StateHasChanged();
        //}

        public async Task RiderSave()
        {
            try
            {

           

                if (string.IsNullOrEmpty(AadhaarFrontPreview) ||
    string.IsNullOrEmpty(AadhaarBackPreview) ||
    string.IsNullOrEmpty(DlFrontPreview) ||
    string.IsNullOrEmpty(DlBackPreview) ||
    string.IsNullOrEmpty(PanFrontPreview) ||
    string.IsNullOrEmpty(PanBackPreview) ||
    string.IsNullOrEmpty(SelfiePreview))
                {
                    ToastService.ShowError(
                        "Please upload all required documents");

                    return;
                }

                string aadhaarFrontUrl = "";
                string aadhaarBackUrl = "";

                string dlFrontUrl = "";
                string dlBackUrl = "";

                string panFrontUrl = "";
                string panBackUrl = "";

                string selfieUrl = "";

                if (AadhaarFrontBytes != null)
                {
                    aadhaarFrontUrl = await FirebaseStorageService.UploadImageAsync(AadhaarFrontBytes,"aadhaar_front.jpg",AadhaarFrontContentType);
                }
                if (AadhaarBackBytes != null)
                {
                    aadhaarBackUrl =await FirebaseStorageService.UploadImageAsync(AadhaarBackBytes,"aadhaar_back.jpg", AadhaarBackContentType);
                }
                if (DlFrontBytes != null)
                {
                    dlFrontUrl =await FirebaseStorageService.UploadImageAsync(DlFrontBytes,"dl_front.jpg",DlFrontContentType);
                }
                if (DlBackBytes != null)
                {
                    dlBackUrl =await FirebaseStorageService.UploadImageAsync(DlBackBytes,"dl_back.jpg",DlBackContentType);
                }
                if (PanFrontBytes != null)
                {
                    panFrontUrl =await FirebaseStorageService.UploadImageAsync(PanFrontBytes,"pan_front.jpg",PanFrontContentType);
                }
                if (PanBackBytes != null)
                {
                    panBackUrl =await FirebaseStorageService.UploadImageAsync(PanBackBytes,"pan_back.jpg",PanBackContentType);
                }
                if (SelfieBytes != null)
                {
                    selfieUrl =await FirebaseStorageService.UploadImageAsync(SelfieBytes,"selfie.jpg",SelfieContentType);
                }

                var user = new UserMasterViewModels
                {
                    UserID = USER_ID,
                    User_Type_Id = User_Type_Id,
                    FirstName = UserVM.FirstName ?? "",
                    LastName = UserVM.LastName ?? "",
                    PhoneNumber = UserVM.PhoneNumber ?? "",
                    Email = UserVM.Email ?? "",
                    DateOfBirth = DateTime.Today,
                    UserName = UserVM.UserName,
                    Password = UserVM.Password ?? "",
                    ProfileImage = selfieUrl,
                    Gender = UserVM.Gender ?? "",
                    LoginTime = UserVM.LoginTime,
                    IsEmailVerified = UserVM.IsEmailVerified,
                    IsPhoneVerified = UserVM.IsPhoneVerified
                };

                await LoginServices .AddUpdateUser_MASTER(user);

                var rider = new RiderViewModels
                {
                    Rider_Id = RiderVm.Rider_Id,
                    UserId = USER_ID,
                    ZoneId = RiderVm.ZoneId,
                    VehicleType = RiderVm.VehicleType,
                    VehicleNumber = RiderVm.VehicleNumber,
                    DrivingLicenseNo = RiderVm.DrivingLicenseNo,
                    LicenseEpireDate = RiderVm.LicenseEpireDate?? DateTime.Now,
                    AadhaarNumber = RiderVm.AadhaarNumber,
                    PanNumber =  RiderVm.PanNumber,
                    CurrentLatitude =  RiderVm.CurrentLatitude,
                    CurrentLongitude =  RiderVm.CurrentLongitude,
                    is_Available = RiderVm.is_Available,
                    ApprovalStatus = RiderVm.ApprovalStatus,
                    AverageRating =   RiderVm.AverageRating,
                    TotalRatings =   RiderVm.TotalRatings,
                    TotalDeliveries =  RiderVm.TotalDeliveries,
                    TotalEarnings =  RiderVm.TotalEarnings,
                    aadhar_image =  string.IsNullOrEmpty(aadhaarFrontUrl)  ? RiderVm.aadhar_image : aadhaarFrontUrl,
                    profile_image = string.IsNullOrEmpty(selfieUrl)? RiderVm.profile_image: selfieUrl,
                    license_image = string.IsNullOrEmpty(dlFrontUrl)? RiderVm.license_image: dlFrontUrl,
                    is_verified =   RiderVm.is_verified,
                    is_submit =  1,
                    WhatsAPP_Number =  RiderVm.WhatsAPP_Number ?? "",
                    PhoneNumber =  RiderVm.PhoneNumber ?? "",
                    Email =   RiderVm.Email ?? "",
                    AddressLine1 =  RiderVm.AddressLine1 ?? "",
                    AddressLine2 =  RiderVm.AddressLine2 ?? "",
                    City =   RiderVm.City ?? "",
                    State =  RiderVm.State ?? "",
                    PinCode =  RiderVm.PinCode ?? "",
                    Latitude =    RiderVm.Latitude,
                    Longitude =  RiderVm.Longitude,
                    aadhar_back_image =string.IsNullOrEmpty(aadhaarBackUrl)? RiderVm.aadhar_back_image: aadhaarBackUrl,
                    license_back_image =string.IsNullOrEmpty(dlBackUrl)? RiderVm.license_back_image: dlBackUrl,
                    pan_image = string.IsNullOrEmpty(panFrontUrl) ? RiderVm.pan_image : panFrontUrl,
                    pan_back_image = string.IsNullOrEmpty(panBackUrl) ? RiderVm.pan_back_image : panBackUrl
                };

                await RiderServices .ADDUPDATE_RIDER_MASTER(rider);


                var ParaId = EncodeAndDecode.EncodeTo64(Convert.ToString(1));
                NavigationManager.NavigateTo($"/Reg/{ParaId}");

                StateHasChanged();

            }
            catch (Exception ex)
            {
                ToastService.ShowError(ex.Message);
            }
        }

        // Pop up Open close
        DocItem? _activeDoc = null;
        bool _showDocPopup = false;

        void OpenDocPopup(DocItem doc)
        {
            _activeDoc = doc;
            _showDocPopup = true;
        }

        void ConfirmUpload()
        {
            if (_activeDoc != null)
                _activeDoc.Uploaded = true;

            _showDocPopup = false;
        }


        // Vehicle  Select 
        string _selVehicle = "Bike";
        bool _agreed = true;


        //doc-upload-grid Grid List

        class DocItem
        {
            public string Name = "";
            public string Icon = "";
            public bool Uploaded;
            public string Type = "";
        }
        List<DocItem> _docs = new()
        {
            new(){Name="Driving Licence",Icon="bi bi-credit-card-2-front", Type="DL"},

            new(){Name="Aadhaar Card",   Icon="bi bi-person-badge", Type="AADHAAR"},
            new(){Name="Pan Card",  Icon="bi bi-bank", Type="PAN"},
            new(){Name="Selfie Photo",   Icon="bi bi-camera", Type="SELFIE"},
        };

        bool IsFormValid()
        {
            return
                !string.IsNullOrWhiteSpace(UserVM.UserName) &&
                !string.IsNullOrWhiteSpace(UserVM.PhoneNumber) &&
                !string.IsNullOrWhiteSpace(UserVM.Email) &&
                UserVM.DateOfBirth != null &&
                !string.IsNullOrEmpty(_selVehicle) &&
                _docs.All(d => d.Uploaded) &&   // all documents uploaded
                _agreed;                        // terms checked
        }
        bool IsDocValid()
        {
            if (_activeDoc == null) return false;

            if (_activeDoc.Type == "DL")
            {
                return !string.IsNullOrWhiteSpace(RiderVm.DrivingLicenseNo)
                    && RiderVm.LicenseEpireDate != null
                    && !string.IsNullOrWhiteSpace(RiderVm.VehicleNumber);
            }
            else if (_activeDoc.Type == "AADHAAR")
            {
                return !string.IsNullOrWhiteSpace(RiderVm.AadhaarNumber);
            }
            else if (_activeDoc.Type == "PAN")
            {
                return !string.IsNullOrWhiteSpace(RiderVm.PanNumber);
            }

            return true; // selfie
        }


        #region Document Upload

        // Aadhaar
        byte[] AadhaarFrontBytes;
        byte[] AadhaarBackBytes;

        string AadhaarFrontPreview;
        string AadhaarBackPreview;

        // PAN
        byte[] PanFrontBytes;
        byte[] PanBackBytes;

        string PanFrontPreview;
        string PanBackPreview;
        // DL
        byte[] DlFrontBytes;
        byte[] DlBackBytes;

        string DlFrontPreview;
        string DlBackPreview;

        // Selfie
        byte[] SelfieBytes;

        string SelfiePreview;

        string AadhaarFrontContentType;
        string AadhaarBackContentType;

        string PanFrontContentType;
        string PanBackContentType;

        string DlFrontContentType;
        string DlBackContentType;

        string SelfieContentType;

        const long MaxFileSize = 10 * 1024 * 1024;
        async Task HandlePreview(
      InputFileChangeEventArgs e,
      Action<byte[]> setBytes,
      Action<string> setContentType,
      Action<string> setPreview)
        {
            try
            {
                var file = e.File;
                if (!file.ContentType.StartsWith("image/"))
                {
                    ToastService.ShowError("Only image files allowed");

                    return;
                }
                if (file.Size > MaxFileSize)
                {
                    ToastService.ShowError("Image size should be below 10 MB");

                    return;
                }
                using var stream =
                    file.OpenReadStream(MaxFileSize);

                using var ms =
                    new MemoryStream();

                await stream.CopyToAsync(ms);

                var bytes = ms.ToArray();

                setBytes(bytes);

                setContentType(file.ContentType);

                setPreview(
                    $"data:{file.ContentType};base64,{Convert.ToBase64String(bytes)}");
            }
            catch (Exception ex)
            {
                ToastService.ShowError(ex.Message);
            }
        }


        async Task RemoveAadhaarFront()
        {
            try
            {
                if (!string.IsNullOrEmpty(
                    RiderVm.aadhar_image))
                {
                    await FirebaseStorageService
                        .DeleteImageAsync(
                            RiderVm.aadhar_image);
                }

                AadhaarFrontBytes = null;

                AadhaarFrontPreview = null;

                AadhaarFrontContentType = null;

                RiderVm.aadhar_image = "";

                await RiderServices
                    .ADDUPDATE_RIDER_MASTER(
                        RiderVm);

                ToastService.ShowSuccess(
                    "Aadhaar front removed");
            }
            catch (Exception ex)
            {
                ToastService.ShowError(ex.Message);
            }
        }

        async Task RemoveAadhaarBack()
        {
            try
            {
                if (!string.IsNullOrEmpty(
                    RiderVm.aadhar_back_image))
                {
                    await FirebaseStorageService
                        .DeleteImageAsync(
                            RiderVm.aadhar_back_image);
                }

                AadhaarBackBytes = null;

                AadhaarBackPreview = null;

                AadhaarBackContentType = null;

                RiderVm.aadhar_back_image = "";

                await RiderServices
                    .ADDUPDATE_RIDER_MASTER(
                        RiderVm);

                ToastService.ShowSuccess(
                    "Aadhaar back removed");
            }
            catch (Exception ex)
            {
                ToastService.ShowError(ex.Message);
            }
        }

        async Task RemoveDlFront()
        {
            try
            {
                if (!string.IsNullOrEmpty(
                    RiderVm.license_image))
                {
                    await FirebaseStorageService
                        .DeleteImageAsync(
                            RiderVm.license_image);
                }

                DlFrontBytes = null;

                DlFrontPreview = null;

                DlFrontContentType = null;

                RiderVm.license_image = "";

                await RiderServices
                    .ADDUPDATE_RIDER_MASTER(
                        RiderVm);

                ToastService.ShowSuccess(
                    "DL front removed");
            }
            catch (Exception ex)
            {
                ToastService.ShowError(ex.Message);
            }
        }

        async Task RemoveDlBack()
        {
            try
            {
                if (!string.IsNullOrEmpty(
                    RiderVm.license_back_image))
                {
                    await FirebaseStorageService
                        .DeleteImageAsync(
                            RiderVm.license_back_image);
                }

                DlBackBytes = null;

                DlBackPreview = null;

                DlBackContentType = null;

                RiderVm.license_back_image = "";

                await RiderServices
                    .ADDUPDATE_RIDER_MASTER(
                        RiderVm);

                ToastService.ShowSuccess(
                    "DL back removed");
            }
            catch (Exception ex)
            {
                ToastService.ShowError(ex.Message);
            }
        }

        async Task RemovePanFront()
        {
            try
            {
                if (!string.IsNullOrEmpty(
                    RiderVm.pan_image))
                {
                    await FirebaseStorageService
                        .DeleteImageAsync(
                            RiderVm.pan_image);
                }

                PanFrontBytes = null;

                PanFrontPreview = null;

                PanFrontContentType = null;

                RiderVm.pan_image = "";

                await RiderServices
                    .ADDUPDATE_RIDER_MASTER(
                        RiderVm);

                ToastService.ShowSuccess(
                    "PAN front removed");
            }
            catch (Exception ex)
            {
                ToastService.ShowError(ex.Message);
            }
        }

        async Task RemovePanBack()
        {
            try
            {
                if (!string.IsNullOrEmpty(
                    RiderVm.pan_back_image))
                {
                    await FirebaseStorageService
                        .DeleteImageAsync(
                            RiderVm.pan_back_image);
                }

                PanBackBytes = null;

                PanBackPreview = null;

                PanBackContentType = null;

                RiderVm.pan_back_image = "";

                await RiderServices
                    .ADDUPDATE_RIDER_MASTER(
                        RiderVm);

                ToastService.ShowSuccess(
                    "PAN back removed");
            }
            catch (Exception ex)
            {
                ToastService.ShowError(ex.Message);
            }
        }

        async Task RemoveSelfie()
        {
            try
            {
                if (!string.IsNullOrEmpty(
                    RiderVm.profile_image))
                {
                    await FirebaseStorageService
                        .DeleteImageAsync(
                            RiderVm.profile_image);
                }

                SelfieBytes = null;

                SelfiePreview = null;

                SelfieContentType = null;

                RiderVm.profile_image = "";

                await RiderServices
                    .ADDUPDATE_RIDER_MASTER(
                        RiderVm);

                ToastService.ShowSuccess(
                    "Selfie removed");
            }
            catch (Exception ex)
            {
                ToastService.ShowError(ex.Message);
            }
        }
        #endregion

    }
}
