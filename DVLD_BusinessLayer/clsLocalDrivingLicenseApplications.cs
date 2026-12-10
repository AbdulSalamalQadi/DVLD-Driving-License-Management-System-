using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

public class clsLocalDrivingLicenseApplications:clsApplications
{
    //private enum Mode { AddNew = 0, Update = 1 }
    public int LocalDrivingLicenseApplicationID { get; set; }
   // public int ApplicationID { get; set; }
    public int LicenseClassID { get; set; }
    Mode _Mode = Mode.AddNew;
    //private Mode _Mode = Mode.AddNew;
    

    private bool _AddNewLDLA()
    {
        this.LocalDrivingLicenseApplicationID = clsLocalDrivingLicenseApplicationsADL.AddNewLocalDrivingLiceseApplication(this.ApplicationID, this.LicenseClassID);
            return (this.LocalDrivingLicenseApplicationID > 0);
      
        return false;
    }
    private bool _UpdataLDLA()
    {
        
        return clsLocalDrivingLicenseApplicationsADL.UpdataLocalDrivingLiceseApplication(this.LocalDrivingLicenseApplicationID, this.ApplicationID, this.LicenseClassID);
    }

    private clsLocalDrivingLicenseApplications(int LocalDrivingLicenseApplicationID, int ApplicationID, int LicenseClassID)
    {
        this.LocalDrivingLicenseApplicationID = LocalDrivingLicenseApplicationID;
        base.ApplicationID = ApplicationID;
        this.LicenseClassID = LicenseClassID;
      
        this._Mode = Mode.Update;
        base._Mode = Mode.Update;
    }


    public clsLocalDrivingLicenseApplications()
    {
        this.LocalDrivingLicenseApplicationID = -1;
       // this.ApplicationID = -1;
        this.LicenseClassID = -1;
        this._Mode = Mode.AddNew;
        base._Mode=Mode.AddNew;
    }

    public static clsLocalDrivingLicenseApplications Find(int ID)
    {
        int ApplicationID = -1;
        int LicenseClassID = -1;

        bool IsFound = clsLocalDrivingLicenseApplicationsADL.GetLocalDrivingLiceseApplicationByID(ID, ref ApplicationID, ref LicenseClassID);
        if(!IsFound)
            return null;

        if(IsFound)
        {


           clsApplications  Applications=clsApplications.FindApplicationByID(ApplicationID);

            if(Applications!=null)
            {
               clsLocalDrivingLicenseApplications FoundLocalDrivingLicensApp = 
                    new clsLocalDrivingLicenseApplications(ID, ApplicationID, LicenseClassID);
                FoundLocalDrivingLicensApp.ApplicationDate= Applications.ApplicationDate;
                FoundLocalDrivingLicensApp.LastStatusDate= Applications.LastStatusDate;
                FoundLocalDrivingLicensApp.ApplicationStatus= Applications.ApplicationStatus;
                FoundLocalDrivingLicensApp.CreatedByUserID= Applications.CreatedByUserID;
                FoundLocalDrivingLicensApp.enApplicationstatus = Applications.enApplicationstatus;
                FoundLocalDrivingLicensApp.ApplicantPersonID = Applications.ApplicantPersonID;
                FoundLocalDrivingLicensApp.PaidFees= Applications.PaidFees;
                FoundLocalDrivingLicensApp.ApplicationTypeID= Applications.ApplicationTypeID;
               

                return FoundLocalDrivingLicensApp;
            }

        }

        return null;

    }

    public static DataTable GetAllLocalDrivingLiceseApplications()
    {
        return clsLocalDrivingLicenseApplicationsADL.GetAllLocalDrivingLiceseApplications();
    }

    public static bool IsLocalDrivingLicenseApplicationsxists(int ID)
    {
        return clsLocalDrivingLicenseApplicationsADL.IsLocalDrivingLiceseApplicationsExists(ID);
    }


    public static bool DeleteLocalDrivingLicenseApplications(int ID)
    {
        bool IsDeleted = false;
        if (clsLocalDrivingLicenseApplicationsADL.IsLocalDrivingLiceseApplicationsExists(ID))
        {
            int ApplicationID = Find(ID).ApplicationID;
            if(clsLocalDrivingLicenseApplicationsADL.DeleteLocalDrivingLicenseApplications (ID)
                ||   DeleteApplication( ApplicationID ) )
                IsDeleted=true;




        }
            return IsDeleted;
    }
    public static bool CheckIfPersoHasAppForLicense(int ApplicationTypeID,int PersonId,int LicenseClassID)
    {
        return clsLocalDrivingLicenseApplicationsADL.IsPersonHasTheSameAppF(ApplicationTypeID, PersonId, LicenseClassID);
    }
   
    public new bool Save()
    {

        if (!base.Save())
            return false;

        switch (_Mode)
        {
            case Mode.AddNew:
                if(_AddNewLDLA())
                {

                    _Mode = Mode.Update;
                    return true;
                }
                break;
            case Mode.Update:

                return _UpdataLDLA();
               
                break;
           
        }
        return false;
    }

}
