namespace Workshop03.Data.Services.Interface
{
    public interface IAgentService
    {
        // CRUD Methods
        Task<IEnumerable<AgentDTO>> GetAllAgents();
        Task<AgentDTO> GetAgentById(int agentId);
        Task<AgentDTO> CreateAgent(AgentDTO agent);
        Task<AgentDTO> UpdateAgent(int agentId, AgentDTO agent);
        Task<bool> DeleteAgent(int agentId);

        Task<int> GetCount();

        // Validation
        Task<bool> AgentExists(int agentId);
        Task<bool> EmailExists(string email);
    }
}
