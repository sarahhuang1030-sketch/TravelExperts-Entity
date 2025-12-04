namespace Workshop03.Data.Services.Interface
{
    public interface IAgencyService
    {

        // CRUD Methods
        Task<IEnumerable<AgencyDTO>> GetAllAgencies();

        Task<AgencyDTO> CreateAgency(AgencyDTO agencyDTO);

        Task<AgencyDTO> UpdateAgency(AgencyDTO agencyDTO, int agencyId);

        Task<AgencyDTO> GetAgencyById(int agencyId);

        Task<bool> DeleteAgency(int agencyId);

        // Relationship Methods
        Task<IEnumerable<AgentDTO>> GetAgentsByAgencyId(int agencyId);
        Task<int> GetAgentCountByAgency(int agencyId);

        Task<int> GetCount();


        // Validation
        Task<bool> AgencyExists(int agencyId);
        Task<bool> HasActiveAgents(int agencyId);

    }
}
