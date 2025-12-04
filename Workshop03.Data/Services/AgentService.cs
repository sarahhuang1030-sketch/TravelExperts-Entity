namespace Workshop03.Data.Services
{
    /// <summary>
    /// Service class for managing travel agent operations including CRUD operations and validation.
    /// </summary>
    public class AgentService : IAgentService
    {
        #region CRUD Methods

        /// <summary>
        /// Creates a new agent in the database.
        /// </summary>
        /// <param name="agent">The agent data transfer object containing the agent information.</param>
        /// <returns>The created agent with the assigned AgentId.</returns>
        /// <exception cref="ArgumentNullException">Thrown when the agent parameter is null.</exception>
        /// <exception cref="ArgumentException">Thrown when an agent with the same email already exists.</exception>
        public Task<AgentDTO> CreateAgent(AgentDTO agent)
        {
            using var context = new TravelExpertsContext();

            ArgumentNullException.ThrowIfNull(agent);

            if (context.Agents.Any(a => a.AgtEmail == agent.AgtEmail))
            {
                throw new ArgumentException("An agent with the same email already exists.");
            }

            if (context.Agents.Any(a => a.AgtBusPhone == agent.AgtBusPhone))
            {
                throw new ArgumentException("An agent with the same business phone already exists.");
            }

            var newAgent = new Agent
            {
                AgtFirstName = agent.AgtFirstName,
                AgtLastName = agent.AgtLastName,
                AgtMiddleInitial = agent.AgtMiddleInitial,
                AgtBusPhone = agent.AgtBusPhone,
                AgtEmail = agent.AgtEmail,
                AgtPosition = agent.AgtPosition,
                AgencyId = agent.AgencyId
            };

            context.Agents.Add(newAgent);
            context.SaveChanges();

            return Task.FromResult(new AgentDTO
            {
                AgentId = newAgent.AgentId,
                AgtFirstName = newAgent.AgtFirstName,
                AgtLastName = newAgent.AgtLastName,
                AgtMiddleInitial = newAgent.AgtMiddleInitial,
                AgtBusPhone = newAgent.AgtBusPhone,
                AgtEmail = newAgent.AgtEmail,
                AgtPosition = newAgent.AgtPosition,
                AgencyId = newAgent.AgencyId
            });
        }

        /// <summary>
        /// Updates an existing agent with new information.
        /// </summary>
        /// <param name="agentId">The unique identifier of the agent to update.</param>
        /// <param name="agent">The agent data transfer object containing the updated information.</param>
        /// <returns>The updated agent.</returns>
        /// <exception cref="ArgumentNullException">Thrown when the agent parameter is null.</exception>
        /// <exception cref="ArgumentException">Thrown when the agent is not found.</exception>
        /// <remarks>
        /// Supports partial updates by checking for null values. Only non-null properties will be updated.
        /// </remarks>
        public Task<AgentDTO> UpdateAgent(int agentId, AgentDTO agent)
        {
            using var context = new TravelExpertsContext();

            ArgumentNullException.ThrowIfNull(agent);

            var existingAgent = context.Agents.Find(agentId) ?? throw new ArgumentException("Agent not found.");

            if (context.Agents.Any(a => a.AgtEmail == agent.AgtEmail && a.AgentId != agentId))
            {
                throw new ArgumentException("An agent with the same email already exists.");
            }
            ;

            if (context.Agents.Any(a => a.AgtBusPhone == agent.AgtBusPhone && a.AgentId != agentId))
            {
                throw new ArgumentException("An agent with the same business phone already exists.");
            }
            ;


            // partial updates by checking for null values
            existingAgent.AgtFirstName = agent.AgtFirstName ?? existingAgent.AgtFirstName;
            existingAgent.AgtLastName = agent.AgtLastName ?? existingAgent.AgtLastName;
            existingAgent.AgtBusPhone = agent.AgtBusPhone ?? existingAgent.AgtBusPhone;
            existingAgent.AgtMiddleInitial = agent.AgtMiddleInitial ?? existingAgent.AgtMiddleInitial;
            existingAgent.AgtEmail = agent.AgtEmail ?? existingAgent.AgtEmail;
            existingAgent.AgtPosition = agent.AgtPosition ?? existingAgent.AgtPosition;
            existingAgent.AgencyId = agent.AgencyId ?? existingAgent.AgencyId;

            context.SaveChanges();

            return Task.FromResult(new AgentDTO
            {
                AgentId = existingAgent.AgentId,
                AgtFirstName = existingAgent.AgtFirstName,
                AgtLastName = existingAgent.AgtLastName,
                AgtBusPhone = existingAgent.AgtBusPhone,
                AgtEmail = existingAgent.AgtEmail,
                AgtPosition = existingAgent.AgtPosition,
                AgencyId = existingAgent.AgencyId
            });
        }

        /// <summary>
        /// Retrieves a specific agent by their ID.
        /// </summary>
        /// <param name="agentId">The unique identifier of the agent.</param>
        /// <returns>The agent if found; otherwise, null.</returns>
        public Task<AgentDTO?> GetAgentById(int agentId)
        {
            using var context = new TravelExpertsContext();

            var agent = context.Agents.Find(agentId);

            if (agent == null)
            {
                return Task.FromResult<AgentDTO?>(null);
            }

            var agentDTO = new AgentDTO
            {
                AgentId = agent.AgentId,
                AgtFirstName = agent.AgtFirstName,
                AgtMiddleInitial = agent.AgtMiddleInitial,
                AgtLastName = agent.AgtLastName,
                AgtBusPhone = agent.AgtBusPhone,
                AgtEmail = agent.AgtEmail,
                AgtPosition = agent.AgtPosition,
                AgencyId = agent.AgencyId
            };

            return Task.FromResult<AgentDTO?>(agentDTO);
        }

        /// <summary>
        /// Retrieves all agents from the database.
        /// </summary>
        /// <returns>A collection of all agents.</returns>
        public Task<IEnumerable<AgentDTO>> GetAllAgents()
        {
            using var context = new TravelExpertsContext();

            var agents = context.Agents.Select(agent => new AgentDTO
            {
                AgentId = agent.AgentId,
                AgtFirstName = agent.AgtFirstName,
                AgtLastName = agent.AgtLastName,
                AgtMiddleInitial = agent.AgtMiddleInitial,
                AgtBusPhone = agent.AgtBusPhone,
                AgtEmail = agent.AgtEmail,
                AgtPosition = agent.AgtPosition,
                AgencyId = agent.AgencyId,
                AgencyCity = agent.Agency!.AgncyCity,
                AgencyAddress = agent.Agency!.AgncyAddress
            }).ToList();

            return Task.FromResult<IEnumerable<AgentDTO>>(agents);
        }


        /// <summary>
        /// Deletes an agent from the database by their ID.
        /// </summary>
        /// <param name="agentId">The unique identifier of the agent to delete.</param>
        /// <returns>True if the agent was successfully deleted; otherwise, false.</returns>
        public Task<bool> DeleteAgent(int agentId)
        {
            using var context = new TravelExpertsContext();

            var agent = context.Agents.Find(agentId);

            if (agent == null)
            {
                return Task.FromResult(false);
            }

            context.Agents.Remove(agent);
            context.SaveChanges();

            return Task.FromResult(true);
        }

        #endregion



        /// <summary>
        /// Checks if an agent exists in the database.
        /// </summary>
        /// <param name="agentId">The unique identifier of the agent to verify.</param>
        /// <returns>True if the agent exists; otherwise, false.</returns>
        public Task<bool> AgentExists(int agentId)
        {
            using var context = new TravelExpertsContext();

            bool exists = context.Agents.Any(a => a.AgentId == agentId);

            return Task.FromResult(exists);
        }

        /// <summary>
        /// Checks if an email address is already registered to an agent.
        /// </summary>
        /// <param name="email">The email address to verify.</param>
        /// <returns>True if the email is already in use; otherwise, false.</returns>
        /// <remarks>
        /// This method should be called during agent creation or update to prevent duplicate email addresses.
        /// </remarks>
        public Task<bool> EmailExists(string email)
        {
            using var context = new TravelExpertsContext();

            bool exists = context.Agents.Any(a => a.AgtEmail == email);
            return Task.FromResult(exists);

        }

        public Task<int> GetCount()
        {
            using var context = new TravelExpertsContext();
            int count = context.Agents.Count();
            return Task.FromResult(count);
        }

    }
}
