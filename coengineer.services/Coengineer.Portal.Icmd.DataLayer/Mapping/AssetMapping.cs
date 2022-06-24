using Coengineer.Portal.Models;

namespace Coengineer.Portal.Icmd.DataLayer
{
    public static class AssetMapping
    {
        #region Map From Dto to Entity
        public static DeviceType MapToDeviceType(DeviceTypeDto deviceType)
        {
            DeviceType newDeviceType = null;

            if (deviceType == null)
                return newDeviceType;

            newDeviceType = new DeviceType
            {
                Id = deviceType.Id,
                Type = deviceType.Type,
                Description = deviceType.Description
            };

            return newDeviceType;
        }

        public static Manufacturer MapToManufacturer(ManufacturerDto manufacturer)
        {
            Manufacturer newManufacturer = null;

            if (manufacturer == null)
                return newManufacturer;

            newManufacturer = new Manufacturer
            {
                Id = manufacturer.Id,
                Name = manufacturer.Name,
                Description = manufacturer.Description
            };

            return newManufacturer;
        }

        public static DeviceModel MapToDeviceModel(DeviceModelDto deviceModel)
        {
            DeviceModel newDeviceModel = null;

            if (deviceModel == null)
                return newDeviceModel;

            newDeviceModel = new DeviceModel
            {
                Id = deviceModel.Id,
                Model = deviceModel.Model,
                Description = deviceModel.Description
            };

            return newDeviceModel;
        }

        public static SkidNumber MapToSkidNumber(SkidNumberDto skidNumber)
        {
            SkidNumber newSkidNumber = null;

            if (skidNumber == null)
                return newSkidNumber;

            newSkidNumber = new SkidNumber
            {
                Id = skidNumber.Id,
                Skid = skidNumber.Skid
            };

            return newSkidNumber;
        }

        public static StandNumber MapToStandNumber(StandNumberDto standNumber)
        {
            StandNumber newStandNumber = null;

            if (standNumber == null)
                return newStandNumber;

            newStandNumber = new StandNumber
            {
                Id = standNumber.Id,
                Stand = standNumber.Stand
            };

            return newStandNumber;
        }

        public static JunctionBoxNumber MapToJunctionBoxNumber(JunctionBoxNumberDto junctionBoxNumber)
        {
            JunctionBoxNumber newJunctionBoxNumber = null;

            if (junctionBoxNumber == null)
                return newJunctionBoxNumber;

            newJunctionBoxNumber = new JunctionBoxNumber
            {
                Id = junctionBoxNumber.Id,
                Junction = junctionBoxNumber.Junction
            };

            return newJunctionBoxNumber;
        }

        public static NatureOfSignal MapToNatureOfSignal(NatureOfSignalDto natureOfSignal)
        {
            NatureOfSignal newNatureOfSignal = null;

            if (natureOfSignal == null)
                return newNatureOfSignal;

            newNatureOfSignal = new NatureOfSignal
            {
                Id = natureOfSignal.Id,
                Signal = natureOfSignal.Signal
            };

            return newNatureOfSignal;
        }

        public static FailState MapToFailState(FailStateDto failState)
        {
            FailState newFailState = null;

            if (failState == null)
                return newFailState;

            newFailState = new FailState
            {
                Id = failState.Id,
                State = failState.State
            };

            return newFailState;
        }

        public static ServiceZone MapToServiceZone(ServiceZoneDto serviceZone)
        {
            ServiceZone newServiceZone = null;

            if (serviceZone == null)
                return newServiceZone;

            newServiceZone = new ServiceZone
            {
                Id = serviceZone.Id,
                Zone = serviceZone.Zone
            };

            return newServiceZone;
        }

        public static ServiceBank MapToServiceBank(ServiceBankDto serviceBank)
        {
            ServiceBank newServiceBank = null;

            if (serviceBank == null)
                return newServiceBank;

            newServiceBank = new ServiceBank
            {
                Id = serviceBank.Id,
                Bank = serviceBank.Bank
            };

            return newServiceBank;
        }

        public static ServiceTrain MapToServiceTrain(ServiceTrainDto serviceTrain)
        {
            ServiceTrain newServiceTrain = null;

            if (serviceTrain == null)
                return newServiceTrain;

            newServiceTrain = new ServiceTrain
            {
                Id = serviceTrain.Id,
                Train = serviceTrain.Train
            };

            return newServiceTrain;
        }

        public static SystemCode MapToSystemCode(SystemCodeDto systemCode)
        {
            SystemCode newSystemCode = null;

            if (systemCode == null)
                return newSystemCode;

            newSystemCode = new SystemCode
            {
                Id = systemCode.Id,
                Code = systemCode.Code
            };

            return newSystemCode;
        }

        public static SubsystemCode MapToSubsystemCode(SubsystemCodeDto subsystemCode)
        {
            SubsystemCode newSubsystemCode = null;

            if (subsystemCode == null)
                return newSubsystemCode;

            newSubsystemCode = new SubsystemCode
            {
                Id = subsystemCode.Id,
                Code = subsystemCode.Code
            };

            return newSubsystemCode;
        }
        #endregion

        #region Map From Entity to Dto
        public static DeviceTypeDto MapToDeviceTypeDto(DeviceType deviceType)
        {
            return new DeviceTypeDto
            {
                Id = deviceType.Id,
                Type = deviceType.Type,
                Description = deviceType.Description
            };
        }

        public static ManufacturerDto MapToManufacturerDto(Manufacturer manufacturer)
        {
            return new ManufacturerDto
            {
                Id = manufacturer.Id,
                Name = manufacturer.Name,
                Description = manufacturer.Description
            };
        }

        public static DeviceModelDto MapToDeviceModelDto(DeviceModel deviceModel)
        {
            return new DeviceModelDto
            {
                Id = deviceModel.Id,
                Model = deviceModel.Model,
                Description = deviceModel.Description
            };
        }

        public static SkidNumberDto MapToSkidNumberDto(SkidNumber skidNumber)
        {
            return new SkidNumberDto
            {
                Id = skidNumber.Id,
                Skid = skidNumber.Skid
            };
        }

        public static StandNumberDto MapToStandNumberDto(StandNumber standNumber)
        {
            return new StandNumberDto
            {
                Id = standNumber.Id,
                Stand = standNumber.Stand
            };
        }

        public static JunctionBoxNumberDto MapToJunctionBoxNumberDto(JunctionBoxNumber junctionBoxNumber)
        {
            return new JunctionBoxNumberDto
            {
                Id = junctionBoxNumber.Id,
                Junction = junctionBoxNumber.Junction
            };
        }

        public static NatureOfSignalDto MapToNatureOfSignalDto(NatureOfSignal natureOfSignal)
        {
            return new NatureOfSignalDto
            {
                Id = natureOfSignal.Id,
                Signal = natureOfSignal.Signal
            };
        }

        public static FailStateDto MapToFailStateDto(FailState failState)
        {
            return new FailStateDto
            {
                Id = failState.Id,
                State = failState.State
            };
        }

        public static ServiceZoneDto MapToServiceZoneDto(ServiceZone serviceZone)
        {
            return new ServiceZoneDto
            {
                Id = serviceZone.Id,
                Zone = serviceZone.Zone
            };
        }

        public static ServiceBankDto MapToServiceBankDto(ServiceBank serviceBank)
        {
            return new ServiceBankDto
            {
                Id = serviceBank.Id,
                Bank = serviceBank.Bank
            };
        }

        public static ServiceTrainDto MapToServiceTrainDto(ServiceTrain serviceTrain)
        {
            return new ServiceTrainDto
            {
                Id = serviceTrain.Id,
                Train = serviceTrain.Train
            };
        }

        public static SystemCodeDto MapToSystemCodeDto(SystemCode systemCode)
        {
            return new SystemCodeDto
            {
                Id = systemCode.Id,
                Code = systemCode.Code
            };
        }

        public static SubsystemCodeDto MapToSubsystemCodeDto(SubsystemCode subsystemCode)
        {
            return new SubsystemCodeDto
            {
                Id = subsystemCode.Id,
                Code = subsystemCode.Code
            };
        }

        public static DeviceReferenceDocumentDto MapToDeviceReferenceDocumentDto(DeviceReferenceDocument deviceRefDoc)
        {
            return new DeviceReferenceDocumentDto
            {
                Id = deviceRefDoc.Id,
                ReferenceDocumentId = deviceRefDoc.ReferenceDocumentId,
                DeviceId = deviceRefDoc.DeviceId,
            };
        }
        #endregion
    }
}
