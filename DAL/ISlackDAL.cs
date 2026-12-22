using System.Collections.Generic;
using Company.DAL.Models;
using Company.Models;

namespace Company.DAL
{
    public interface ISlackDAL
    {
        List<SlackOAuthCredentials> GetAllSlackCredentials(string appId);
        SlackOAuthCredentials GetSingleSlackCredentials(string appId, string teamId);
        void AddSlackCredentials(SlackOAuthCredentials slackCredentials);
        void DeleteSingleSlackCredentials(string appId, string teamId);
    }
}
