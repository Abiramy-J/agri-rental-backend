using AgriRental.Application.Interfaces.IServices;
using AgriRental.Application.Models.Request;
using AgriRental.Domain.Enums;
using AgriRental.Domain.ValueObjects.Ids;
using Grpc.Core;

namespace AgriRental.Grpc.Services;

public class MachineGrpcService : MachineService.MachineServiceBase
{
    private readonly IMachineService _machineService;
    private readonly ILogger<MachineGrpcService> _logger;

    public MachineGrpcService(IMachineService machineService, ILogger<MachineGrpcService> logger)
    {
        _machineService = machineService;
        _logger = logger;
    }

    public override async Task<MachineResponse> GetMachine(GetMachineRequest request, ServerCallContext context)
    {
        _logger.LogInformation("Getting machine with ID: {MachineId}", request.Id);

        var machine = await _machineService.GetByIdAsync(new MachineId(Guid.Parse(request.Id)), context.CancellationToken);

        if (machine == null)
        {
            throw new RpcException(new Status(StatusCode.NotFound, "Machine not found"));
        }

        return new MachineResponse
        {
            Id = machine.Id.Value.ToString(),
            OwnerId = machine.OwnerId.Value.ToString(),
            OwnerName = machine.OwnerName,
            Name = machine.Name,
            Description = machine.Description ?? "",
            MachineType = (int)machine.MachineType,
            Status = (int)machine.Status,
            HourlyRate = (double)machine.HourlyRate,
            DailyRate = (double)(machine.DailyRate ?? 0),
            PerAcreRate = (double)(machine.PerAcreRate ?? 0),
            Location = machine.Location,
            District = machine.District,
            City = machine.City ?? "",
            PrimaryImageUrl = machine.PrimaryImageUrl ?? "",
            AverageRating = machine.AverageRating,
            TotalReviews = machine.TotalReviews,
            HasOperator = machine.HasOperator,
            OperatorChargePerHour = (double)(machine.OperatorChargePerHour ?? 0)
        };
    }

    public override async Task<MachinesResponse> GetMachines(GetMachinesRequest request, ServerCallContext context)
    {
        var machines = await _machineService.GetAllAsync(context.CancellationToken);
        var machineList = machines.ToList();

        var response = new MachinesResponse
        {
            TotalCount = machineList.Count
        };

        foreach (var machine in machineList)
        {
            response.Machines.Add(new MachineResponse
            {
                Id = machine.Id.Value.ToString(),
                OwnerId = machine.OwnerId.Value.ToString(),
                OwnerName = machine.OwnerName,
                Name = machine.Name,
                Description = machine.Description ?? "",
                MachineType = (int)machine.MachineType,
                Status = (int)machine.Status,
                HourlyRate = (double)machine.HourlyRate,
                DailyRate = (double)(machine.DailyRate ?? 0),
                PerAcreRate = (double)(machine.PerAcreRate ?? 0),
                Location = machine.Location,
                District = machine.District,
                City = machine.City ?? "",
                PrimaryImageUrl = machine.PrimaryImageUrl ?? "",
                AverageRating = machine.AverageRating,
                TotalReviews = machine.TotalReviews,
                HasOperator = machine.HasOperator,
                OperatorChargePerHour = (double)(machine.OperatorChargePerHour ?? 0)
            });
        }

        return response;
    }

    public override async Task<MachinesResponse> GetAvailableMachines(GetAvailableMachinesRequest request, ServerCallContext context)
    {
        var startDate = DateTime.Parse(request.StartDate);
        var endDate = DateTime.Parse(request.EndDate);
        MachineType? machineType = request.MachineType > 0 ? (MachineType)request.MachineType : null;

        var machines = await _machineService.GetAvailableAsync(
            startDate,
            endDate,
            string.IsNullOrEmpty(request.District) ? null : request.District,
            machineType,
            context.CancellationToken);

        var machineList = machines.ToList();
        var response = new MachinesResponse { TotalCount = machineList.Count };

        foreach (var machine in machineList)
        {
            response.Machines.Add(MapToResponse(machine));
        }

        return response;
    }

    public override async Task<MachinesResponse> SearchMachines(SearchMachinesRequest request, ServerCallContext context)
    {
        var searchRequest = new MachineSearchRequest(
            SearchTerm: string.IsNullOrEmpty(request.SearchTerm) ? null : request.SearchTerm,
            District: string.IsNullOrEmpty(request.District) ? null : request.District,
            MachineType: request.MachineType > 0 ? (MachineType)request.MachineType : null,
            MinPrice: request.MinPrice > 0 ? (decimal)request.MinPrice : null,
            MaxPrice: request.MaxPrice > 0 ? (decimal)request.MaxPrice : null
        );

        var machines = await _machineService.SearchAsync(searchRequest, context.CancellationToken);
        var machineList = machines.ToList();
        var response = new MachinesResponse { TotalCount = machineList.Count };

        foreach (var machine in machineList)
        {
            response.Machines.Add(MapToResponse(machine));
        }

        return response;
    }

    private static MachineResponse MapToResponse(Application.Models.Dtos.MachineDto machine)
    {
        return new MachineResponse
        {
            Id = machine.Id.Value.ToString(),
            OwnerId = machine.OwnerId.Value.ToString(),
            OwnerName = machine.OwnerName,
            Name = machine.Name,
            Description = machine.Description ?? "",
            MachineType = (int)machine.MachineType,
            Status = (int)machine.Status,
            HourlyRate = (double)machine.HourlyRate,
            DailyRate = (double)(machine.DailyRate ?? 0),
            PerAcreRate = (double)(machine.PerAcreRate ?? 0),
            Location = machine.Location,
            District = machine.District,
            City = machine.City ?? "",
            PrimaryImageUrl = machine.PrimaryImageUrl ?? "",
            AverageRating = machine.AverageRating,
            TotalReviews = machine.TotalReviews,
            HasOperator = machine.HasOperator,
            OperatorChargePerHour = (double)(machine.OperatorChargePerHour ?? 0)
        };
    }
}
