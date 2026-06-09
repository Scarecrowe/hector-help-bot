namespace HectorHelp.Bot.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Net;
    using System.Net.Http;
    using System.Threading.Tasks;
    using System.Web.Http;
    
    using Core.Commands;
    using Core.Extensions;
    using Domain;
    using Services.Commands;
    using Services.Exceptions;

    using Microsoft.Bot.Connector;
    
    [BotAuthentication]
    public class MessagesController : ApiController
    {
        private readonly CommandDispatcher dispatcher;
        private ConnectorClient connector;
        private StateClient state;
        private BotData session;
        private Activity reply;
        private string previous;
        private ICommand command;
        private VictimType victimType;

        public MessagesController()
        {
            this.dispatcher = new CommandDispatcher();
            this.connector = null;
            this.state = null;
            this.session = null;
            this.reply = null;
            this.previous = null;
        }

        public async Task<HttpResponseMessage> Post([FromBody]Activity activity)
        {
            this.connector = new ConnectorClient(new Uri(activity.ServiceUrl));
            
            this.state = activity.GetStateClient();
            this.session = await this.state.BotState.GetUserDataAsync(activity.ChannelId, activity.From.Id);
            this.previous = this.session.GetProperty<string>(StateKeys.PreviousCommand);
            this.command = null;
            this.victimType = this.session.GetProperty<VictimType>(StateKeys.Victim);
            
            if (activity.Type == ActivityTypes.Message)
            {
                if (activity.Text.StartsWith("/"))
                {
                    this.InternalMessage(activity);
                }
                else
                {
                    var text = activity.Text.RemovePunctuation();
                    var words = text.Words();

                    if (words.Length == 0)
                    {
                        throw new InvalidCommandException("No words contained within message");
                    }
                    
                    switch (this.victimType)
                    {
                        case VictimType.Child:
                            if (!string.IsNullOrEmpty(this.previous) 
                                && this.previous != "NoMatchingCommand"
                                && this.previous != "WelcomeCommand")
                            {
                                // A previous command was ran so we need to respond appropriately to 
                                // the response of the previous command
                                switch (this.previous)
                                {
                                    case "ProfessionalPromptCommand":
                                        this.command =
                                            (ICommand)
                                            this.dispatcher.Dispatch(
                                                new ProfessionalResponseCommand { Words = words, Activity = activity });
                                        break;

                                    case "MentorPromptCommand":
                                        this.command =
                                            (ICommand)
                                            this.dispatcher.Dispatch(
                                                new MentorResponseCommand() { Words = words, Activity = activity });
                                        break;
                                }
                            }
                            else
                            {
                                // No previous command was ran so we are either at the begining or the bot didn't
                                // understand the command it was given.

                                // Serious words that cause action for the police
                                if (words.Matches(Police.Words))
                                {
                                    this.command = new PoliceCommand();
                                    break;
                                }
                                
                                // Words that are not as serious the police words but are serious enough 
                                // to warrant professional services.
                                if (words.Matches(ProfessionalServices.Words))
                                {
                                    this.command = new ProfessionalPromptCommand();
                                    break;
                                }

                                // Any keywords that aren't serious and can be forfilled by a topic in the
                                // vetter forum.
                                if (words.Matches(Forum.Words))
                                {
                                    this.command = new ForumCommand();
                                    break;
                                }

                                //TODO: More info is needed, this can be taken out as it will ask this if the users
                                //TODO: response didn't match any command
                                if (words.Matches(InfoNeeded.Words))
                                {
                                    this.command = new NoMatchingCommand();
                                    break;
                                }
                            }

                            break;
                    }

                    if (this.command == null)
                    {
                        this.command = new NoMatchingCommand();
                    }                
                }

                if (this.command == null)
                {
                    this.command = new NoMatchingCommand();
                }

                this.session.SetProperty<string>(StateKeys.PreviousCommand, this.command.GetType().Name);
                await this.state.BotState.SetUserDataAsync(activity.ChannelId, activity.From.Id, this.session);

                this.reply = activity.CreateReply((string)this.dispatcher.Dispatch(this.command));
                await this.connector.Conversations.ReplyToActivityAsync(this.reply);
            }
            else
            {
                HandleSystemMessage(activity);
            }
            
            var response = this.Request.CreateResponse(HttpStatusCode.OK);
            return response;
        }

        private void InternalMessage(Activity activity)
        {
            var args = activity.Text.Split(' ');
            switch (args[0].Replace("/", ""))
            {
                case "start":
                    this.StartHector(args);
                    break;
            }
        }

        private void StartHector(IReadOnlyList<string> args)
        {
            if (args.Count == 1)
            {
                throw new InvalidStartException("No victim param has been supplied");
            }

            this.victimType =
                (VictimType)
                Enum.Parse(
                    typeof(VictimType),
                    args[1].First().ToString().ToUpper() + args[1].Substring(1));

            this.command = new WelcomeCommand();
        }

        private static Activity HandleSystemMessage(Activity message)
        {
            if (message.Type == ActivityTypes.DeleteUserData)
            {
                // Implement user deletion here
                // If we handle user deletion, return a real message
            }
            else if (message.Type == ActivityTypes.ConversationUpdate)
            {
                // Handle conversation state changes, like members being added and removed
                // Use Activity.MembersAdded and Activity.MembersRemoved and Activity.Action for info
                // Not available in all channels
                if (message.MembersAdded.Count > 0)
                {
                    //return message.CreateReply($"Hi my name is Hector. How can i help?");
                }
            }
            else if (message.Type == ActivityTypes.ContactRelationUpdate)
            {
                // Handle add/remove from contact lists
                // Activity.From + Activity.Action represent what happened
            }
            else if (message.Type == ActivityTypes.Typing)
            {
                // Handle knowing tha the user is typing
            }
            else if (message.Type == ActivityTypes.Ping)
            {
            }

            return null;
        }
    }
}