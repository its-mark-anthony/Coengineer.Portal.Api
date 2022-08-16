using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Coengineer.Portal.EngineeringDb.DataLayer
{
    public class AssetConfiguration : IEntityTypeConfiguration<Device>
    {
        public void Configure(EntityTypeBuilder<Device> builder)
        {
            builder
                .HasOne(device => device.Tag)
                .WithOne()
                .HasPrincipalKey<Tag>(tag => tag.Id)
                .HasForeignKey<Device>(device => device.TagId)
                .OnDelete(DeleteBehavior.Cascade);

            builder
                .HasOne(device => device.Type)
                .WithOne()
                .HasPrincipalKey<DeviceType>(deviceType => deviceType.Id)
                .HasForeignKey<Device>(device => device.DeviceTypeId)
                .OnDelete(DeleteBehavior.Cascade);

            builder
                .HasOne(device => device.Manufacturer)
                .WithOne()
                .HasPrincipalKey<Manufacturer>(manufacturer => manufacturer.Id)
                .HasForeignKey<Device>(device => device.ManufacturerId)
                .OnDelete(DeleteBehavior.Cascade);

            builder
                .HasOne(device => device.Model)
                .WithOne()
                .HasPrincipalKey<DeviceModel>(deviceModel => deviceModel.Id)
                .HasForeignKey<Device>(device => device.DeviceModelId)
                .OnDelete(DeleteBehavior.Cascade);

            builder
                .HasOne(device => device.SkidNumber)
                .WithOne()
                .HasPrincipalKey<SkidNumber>(skidNumber => skidNumber.Id)
                .HasForeignKey<Device>(device => device.SkidNumberId)
                .OnDelete(DeleteBehavior.Cascade);

            builder
                .HasOne(device => device.StandNumber)
                .WithOne()
                .HasPrincipalKey<StandNumber>(standNumber => standNumber.Id)
                .HasForeignKey<Device>(device => device.StandNumberId)
                .OnDelete(DeleteBehavior.Cascade);

            builder
                .HasOne(device => device.JunctionBoxNumber)
                .WithOne()
                .HasPrincipalKey<JunctionBoxNumber>(junctionBoxNumber => junctionBoxNumber.Id)
                .HasForeignKey<Device>(device => device.JunctionBoxNumberId)
                .OnDelete(DeleteBehavior.Cascade);

            builder
                .HasOne(device => device.NatureOfSignal)
                .WithOne()
                .HasPrincipalKey<NatureOfSignal>(natureOfSignal => natureOfSignal.Id)
                .HasForeignKey<Device>(device => device.NatureOfSignalId)
                .OnDelete(DeleteBehavior.Cascade);

            builder
                .HasOne(device => device.FailState)
                .WithOne()
                .HasPrincipalKey<FailState>(failState => failState.Id)
                .HasForeignKey<Device>(device => device.FailStateId)
                .OnDelete(DeleteBehavior.Cascade);

            builder
                .HasOne(device => device.Zone)
                .WithOne()
                .HasPrincipalKey<ServiceZone>(serviceZone => serviceZone.Id)
                .HasForeignKey<Device>(device => device.ZoneId)
                .OnDelete(DeleteBehavior.Cascade);

            builder
                .HasOne(device => device.Bank)
                .WithOne()
                .HasPrincipalKey<ServiceBank>(serviceBank => serviceBank.Id)
                .HasForeignKey<Device>(device => device.BankId)
                .OnDelete(DeleteBehavior.Cascade);

            builder
                .HasOne(device => device.Train)
                .WithOne()
                .HasPrincipalKey<ServiceTrain>(serviceTrain => serviceTrain.Id)
                .HasForeignKey<Device>(device => device.TrainId)
                .OnDelete(DeleteBehavior.Cascade);

            builder
                .HasOne(device => device.SystemCode)
                .WithOne()
                .HasPrincipalKey<SystemCode>(systemCode => systemCode.Id)
                .HasForeignKey<Device>(device => device.SystemCodeId)
                .OnDelete(DeleteBehavior.Cascade);

            builder
                .HasOne(device => device.SubsystemCode)
                .WithOne()
                .HasPrincipalKey<SubsystemCode>(subsystemCode => subsystemCode.Id)
                .HasForeignKey<Device>(device => device.SubsystemCodeId)
                .OnDelete(DeleteBehavior.Cascade);

            builder
                .HasOne(device => device.DeviceAttribute)
                .WithOne()
                .HasPrincipalKey<DeviceAttribute>(deviceAttrib => deviceAttrib.Id)
                .HasForeignKey<Device>(device => device.DeviceAttributeId)
                .OnDelete(DeleteBehavior.Cascade);

            builder
                .HasMany(device => device.DeviceReferenceDocuments)
                .WithOne(deviceRef => deviceRef.Device)
                .HasForeignKey(deviceRef => deviceRef.DeviceId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
