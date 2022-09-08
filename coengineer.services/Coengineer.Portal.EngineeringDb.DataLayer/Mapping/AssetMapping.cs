using Coengineer.Portal.Models;
using System;
using System.Linq;

namespace Coengineer.Portal.EngineeringDb.DataLayer
{
    public static class AssetMapping
    {
        #region Map From Dto to Entity
        public static Tag MapToTag(TagDto tag)
        {
            Tag newTag = null;

            if (tag == null)
                return newTag;

            newTag = new Tag
            {
                Id = tag.Id,
                AssetName = tag.AssetName,
                AssetDescription = tag.AssetDescription
            };

            return newTag;
        }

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
                Code = subsystemCode.Code,
                SystemId = subsystemCode.SystemId
            };

            return newSubsystemCode;
        }

        public static ReferenceDocument MapToReferenceDocument
            (ReferenceDocumentDto referenceDocument)
        {
            return referenceDocument == null ? null :
                new ReferenceDocument
            {
                Id = referenceDocument.Id,
                DocumentNumber = referenceDocument.DocumentNumber,
                ReferenceDocumentTypeId = referenceDocument.ReferenceDocumentTypeId,
                ReferenceDocumentType = referenceDocument.ReferenceDocumentType != null ?
                    MapToReferenceDocumentType(referenceDocument.ReferenceDocumentType) : null
            };
        }

        public static ReferenceDocumentType MapToReferenceDocumentType
            (ReferenceDocumentTypeDto referenceDocumentType)
        {
            return referenceDocumentType == null ? null : 
                new ReferenceDocumentType
            {
                Id = referenceDocumentType.Id,
                Type = referenceDocumentType.Type,
            };
        }
        #endregion

        #region Map From Entity to Dto
        public static TagDto MapToTagDto(Tag tag)
        {
            return new TagDto
            {
                Id = tag.Id,
                AssetName = tag.AssetName,
                AssetDescription = tag.AssetDescription
            };
        }

        public static DeviceTypeDto MapToDeviceTypeDto(DeviceType deviceType)
        {
            return new DeviceTypeDto
            {
                Id = deviceType.Id,
                Type = deviceType.Type,
                Description = deviceType.Description,
                DeviceTypeIos = deviceType.DeviceTypeIos?
                    .Select(item => MapToDeviceTypeIoDto(item)).ToArray()
            };
        }

        public static DeviceTypeIoDto MapToDeviceTypeIoDto(DeviceTypeIo typeIo)
        {
            return new DeviceTypeIoDto
            {
                Id = typeIo.Id,
                DeviceTypeId = typeIo.DeviceTypeId,
                IoClassification = typeIo.IoClassification,
                IoDescription = typeIo.IoDescription,
                IoType = typeIo.IoType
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
                ReferenceDocument = deviceRefDoc.ReferenceDocument != null ?
                    MapToReferenceDocumentDto(deviceRefDoc.ReferenceDocument) : null,
                ReferenceDocumentTypeId = deviceRefDoc.ReferenceDocumentTypeId,
                ReferenceDocumentType = deviceRefDoc.ReferenceDocumentType != null ?
                    MapToReferenceDocumentTypeDto(deviceRefDoc.ReferenceDocumentType) : null,
                DeviceId = deviceRefDoc.DeviceId
            };
        }

        public static ReferenceDocumentDto MapToReferenceDocumentDto
            (ReferenceDocument referenceDocument)
        {
            return new ReferenceDocumentDto
            {
                Id = referenceDocument.Id,
                DocumentNumber = referenceDocument.DocumentNumber,
                ReferenceDocumentTypeId = referenceDocument.ReferenceDocumentTypeId,
                ReferenceDocumentType = referenceDocument.ReferenceDocumentType != null ?
                    MapToReferenceDocumentTypeDto(referenceDocument.ReferenceDocumentType) : null,
            };
        }

        public static DeviceTypeIoDto MapToTagIoDto(DeviceTypeIo deviceIo)
        {
            return new DeviceTypeIoDto
            {
                Id = deviceIo.Id,
                DeviceTypeId = deviceIo.DeviceTypeId,
                IoType = deviceIo.IoType,
                IoClassification = deviceIo.IoClassification,
                IoDescription = deviceIo.IoDescription
            };
        }

        public static DeviceDto MapToDeviceDto
            (Device device)
        {
            return new DeviceDto
            {
                Id = device.Id,
                IsInstrument = device.IsInstrument,
                Tag = device.Tag != null ? MapToTagDto(device.Tag) : null,
                Type = device.Type != null ? MapToDeviceTypeDto(device.Type) : null,
                Manufacturer = device.Manufacturer != null ?
                    MapToManufacturerDto(device.Manufacturer) : null,
                Model = device.Model != null ? MapToDeviceModelDto(device.Model) : null,
                ConnectionParent = device.ConnectionParent,
                InstrumentParent = device.InstrumentParent,
                Package = device.Package,
                PackageName = device.PackageName,
                DesignOwner = device.DesignOwner,
                IsControlled = device.IsControlled,
                AssetSubtype = device.AssetSubtype,
                AssetDiscipline = device.AssetDiscipline,
                AssetLocation = device.AssetLocation,
                LocationDescription = device.DesignOwner,
                LocationTwo = device.LocationTwo,
                ControlCabinet = device.ControlCabinet,
                Direction = device.Direction,
                Elevation = device.Elevation,
                OffsetDetail = device.OffsetDetail,
                PowerSource = device.PowerSource,
                PowerSourceLocation = device.PowerSourceLocation,
                PowerSourceTwo = device.PowerSourceTwo,
                PowerSourceTwoLocation = device.PowerSourceTwoLocation,
                LoadKw = device.LoadKw,
                Voltage = device.Voltage,
                PowerFactor = device.PowerFactor,
                LoadEfficiency = device.LoadEfficiency,
                DeratingFactor = device.DeratingFactor,
                FullLoadAmps = device.FullLoadAmps,
                Dimension = device.Dimension,
                SequenceNumber = device.SequenceNumber,
                ServiceDescription = device.ServiceDescription,
                LineVesselNumber = device.LineVesselNumber,
                Plant = device.Plant,
                Area = device.Area,
                VendorSupplied = device.VendorSupplied,
                AfdHubNumber = device.AfdHubNumber,
                ChannelNumber = device.ChannelNumber,
                ControlPanelNumber = device.ControlPanelNumber,
                DpDaCoupler = device.DpDaCoupler,
                DpDpCoupler = device.DpDpCoupler,
                DpNodeAddress = device.DpNodeAddress,
                FieldPanelNumber = device.FieldPanelNumber,
                GsdType = device.GsdType,
                PaNodeAddress = device.PaNodeAddress,
                PlcNumber = device.PlcNumber,
                PlcSlotNumber = device.PlcSlotNumber,
                RioRackNumber = device.RioRackNumber,
                SoftwareModuleName = device.SoftwareModuleName,
                TerminalNumber = device.TerminalNumber,
                CalibratedRangeMax = device.CalibratedRangeMax,
                CalibratedRangeMin = device.CalibratedRangeMin,
                CrUnits = device.CrUnits,
                ProcessRangeMax = device.ProcessRangeMax,
                ProcessRangeMin = device.ProcessRangeMin,
                PrUnits = device.PrUnits,
                SkidNumber = device.SkidNumber != null ? MapToSkidNumberDto(device.SkidNumber) : null,
                StandNumber = device.StandNumber != null ?
                    MapToStandNumberDto(device.StandNumber) : null,
                RlPositionChainage = device.RlPositionChainage,
                JunctionBoxNumber = device.JunctionBoxNumber != null ?
                    MapToJunctionBoxNumberDto(device.JunctionBoxNumber) : null,
                NatureOfSignal = device.NatureOfSignal != null ?
                    MapToNatureOfSignalDto(device.NatureOfSignal) : null,
                FailState = device.FailState != null ? MapToFailStateDto(device.FailState) : null,
                Revision = device.Revision,
                RevisionChanges = device.RevisionChanges,
                Zone = device.Zone != null ? MapToServiceZoneDto(device.Zone) : null,
                Bank = device.Bank != null ? MapToServiceBankDto(device.Bank) : null,
                Service = device.Service,
                Variable = device.Variable,
                Train = device.Train != null ? MapToServiceTrainDto(device.Train) : null,
                SystemCode = device.SystemCode != null ? MapToSystemCodeDto(device.SystemCode) : null,
                SubsystemCode = device.SubsystemCode != null ?
                    MapToSubsystemCodeDto(device.SubsystemCode) : null,
                DeviceReferenceDocuments = device.DeviceReferenceDocuments?
                    .Select(item => MapToDeviceReferenceDocumentDto(item)).ToArray(),
                DeviceTypeId = device.DeviceTypeId,
                ProjectId = device.ProjectId,
                TagId = device.TagId,
                DeviceModelId = device.DeviceModelId,
                ManufacturerId = device.ManufacturerId,
                SkidNumberId = device.SkidNumberId,
                StandNumberId = device.StandNumberId,
                JunctionBoxNumberId = device.JunctionBoxNumberId,
                NatureOfSignalId = device.NatureOfSignalId,
                FailStateId = device.FailStateId,
                ZoneId = device.ZoneId,
                BankId = device.BankId,
                TrainId = device.TrainId,
                SystemCodeId = device.SystemCodeId,
                SubsystemCodeId = device.SubsystemCodeId,
            };
        }

        public static ReferenceDocumentTypeDto MapToReferenceDocumentTypeDto
            (ReferenceDocumentType referenceDocumentType)
        {
            return new ReferenceDocumentTypeDto
            {
                Id = referenceDocumentType.Id,
                Type = referenceDocumentType.Type,
            };
        }
        #endregion

        #region Map From Commad Model to Entity
        public static void MapUpdateCommandModelToDevice(ref Device device, AssetUpdateCommandModel updateCommandModel)
        {
            if (updateCommandModel == null)
                return;

            device.IsInstrument = updateCommandModel.IsInstrument;
            device.VendorSupplied = updateCommandModel.VendorSupplied;
            device.IsControlled = updateCommandModel.IsControlled;
            device.LoadKw = updateCommandModel.LoadKw;
            device.Voltage = updateCommandModel.Voltage;
            device.FullLoadAmps = updateCommandModel.FullLoadAmps;
            device.Revision = updateCommandModel.Revision;
            device.RevisionChanges = updateCommandModel.RevisionChanges;
            device.ConnectionParent = updateCommandModel.ConnectionParent;
            device.InstrumentParent = updateCommandModel.InstrumentParent;
            device.Package = updateCommandModel.Package;
            device.PackageName = updateCommandModel.PackageName;
            device.DesignOwner = updateCommandModel.DesignOwner;
            device.AssetSubtype = updateCommandModel.AssetSubtype;
            device.AssetDiscipline = updateCommandModel.AssetDiscipline;
            device.AssetLocation = updateCommandModel.AssetLocation;
            device.LocationDescription = updateCommandModel.LocationDescription;
            device.LocationTwo = updateCommandModel.LocationTwo;
            device.ControlCabinet = updateCommandModel.ControlCabinet;
            device.Direction = updateCommandModel.Direction;
            device.Elevation = updateCommandModel.Elevation;
            device.OffsetDetail = updateCommandModel.OffsetDetail;
            device.PowerSource = updateCommandModel.PowerSource;
            device.PowerSourceLocation = updateCommandModel.PowerSourceLocation;
            device.PowerSourceTwo = updateCommandModel.PowerSourceTwo;
            device.PowerSourceTwoLocation = updateCommandModel.PowerSourceTwoLocation;
            device.PowerFactor = updateCommandModel.PowerFactor;
            device.LoadEfficiency = updateCommandModel.LoadEfficiency;
            device.DeratingFactor = updateCommandModel.DeratingFactor;
            device.Dimension = updateCommandModel.Dimension;
            device.SequenceNumber = updateCommandModel.SequenceNumber;
            device.ServiceDescription = updateCommandModel.ServiceDescription;
            device.LineVesselNumber = updateCommandModel.LineVesselNumber;
            device.Plant = updateCommandModel.Plant;
            device.Area = updateCommandModel.Area;
            device.RlPositionChainage = updateCommandModel.RlPositionChainage;
            device.Service = updateCommandModel.Service;
            device.Variable = updateCommandModel.Variable;
            device.AfdHubNumber = updateCommandModel.AfdHubNumber;
            device.ChannelNumber = updateCommandModel.ChannelNumber;
            device.ControlPanelNumber = updateCommandModel.ControlPanelNumber;
            device.DpDaCoupler = updateCommandModel.DpDaCoupler;
            device.DpDpCoupler = updateCommandModel.DpDpCoupler;
            device.DpNodeAddress = updateCommandModel.DpNodeAddress;
            device.FieldPanelNumber = updateCommandModel.FieldPanelNumber;
            device.GsdType = updateCommandModel.GsdType;
            device.PaNodeAddress = updateCommandModel.PaNodeAddress;
            device.PlcNumber = updateCommandModel.PlcNumber;
            device.PlcSlotNumber = updateCommandModel.PlcSlotNumber;
            device.RioRackNumber = updateCommandModel.RioRackNumber;
            device.SoftwareModuleName = updateCommandModel.SoftwareModuleName;
            device.TerminalNumber = updateCommandModel.TerminalNumber;
            device.CalibratedRangeMax = updateCommandModel.CalibratedRangeMax;
            device.CalibratedRangeMin = updateCommandModel.CalibratedRangeMin;
            device.CrUnits = updateCommandModel.CrUnits;
            device.ProcessRangeMax = updateCommandModel.ProcessRangeMax;
            device.ProcessRangeMin = updateCommandModel.ProcessRangeMin;
            device.PrUnits = updateCommandModel.PrUnits;

            device.TagId = updateCommandModel.Tag?.Id ?? Guid.Empty;
            device.Tag ??= MapToTag(updateCommandModel.Tag);

            device.DeviceTypeId = updateCommandModel.Type?.Id ?? Guid.Empty;
            device.Type ??= MapToDeviceType(updateCommandModel.Type);

            device.ManufacturerId = updateCommandModel.Manufacturer?.Id ?? null;
            device.Manufacturer ??= MapToManufacturer(updateCommandModel.Manufacturer);

            device.DeviceModelId = updateCommandModel.Model?.Id ?? null;
            device.Model ??= MapToDeviceModel(updateCommandModel.Model);

            device.SkidNumberId = updateCommandModel.SkidNumber?.Id ?? null;
            device.SkidNumber ??= MapToSkidNumber(updateCommandModel.SkidNumber);

            device.StandNumberId = updateCommandModel.StandNumber?.Id ?? null;
            device.StandNumber ??= MapToStandNumber(updateCommandModel.StandNumber);

            device.JunctionBoxNumberId = updateCommandModel.JunctionBoxNumber?.Id ?? null;
            device.JunctionBoxNumber ??= MapToJunctionBoxNumber(updateCommandModel.JunctionBoxNumber);

            device.NatureOfSignalId = updateCommandModel.NatureOfSignal?.Id ?? null;
            device.NatureOfSignal ??= MapToNatureOfSignal(updateCommandModel.NatureOfSignal);

            device.FailStateId = updateCommandModel.FailState?.Id ?? null;
            device.FailState ??= MapToFailState(updateCommandModel.FailState);

            device.ZoneId = updateCommandModel.Zone?.Id ?? null;
            device.Zone ??= MapToServiceZone(updateCommandModel.Zone);

            device.BankId = updateCommandModel.Bank?.Id ?? null;
            device.Bank ??= MapToServiceBank(updateCommandModel.Bank);

            device.TrainId = updateCommandModel.Train?.Id ?? null;
            device.Train ??= MapToServiceTrain(updateCommandModel.Train);

            device.SystemCodeId = updateCommandModel.SystemCode?.Id ?? null;
            device.SystemCode ??= MapToSystemCode(updateCommandModel.SystemCode);

            device.SubsystemCodeId = updateCommandModel.SubsystemCode?.Id ?? null;
            device.SubsystemCode ??= MapToSubsystemCode(updateCommandModel.SubsystemCode);
        }
        #endregion
    }
}
