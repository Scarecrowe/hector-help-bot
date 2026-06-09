namespace HectorHelp.Core.Commands
{
    using System;
    using System.Linq;
    using System.Reflection;
    
    public class CommandDispatcher : ICommandDispatcher
    {
        public object Dispatch<T>(T args)
            where T : ICommand
        {
            var baseInterface = typeof(IHandleCommand<>);
            var handlerType = baseInterface.MakeGenericType(args.GetType());

            var handlers = this.GetHandlers(handlerType);

            if (handlers.Length == 0)
            {
                throw new MissingHandlerException();
            }
                
            var instance = Activator.CreateInstance(handlers[0]);
            return handlerType.GetMethod("Handle").Invoke(instance, new object[] { args });
        }

        private Type[] GetHandlers(Type type)
        {
            return AppDomain.CurrentDomain.GetAssemblies()
                .SelectMany(s => s.GetTypes())
                .Where(type.IsAssignableFrom).ToArray();
        }
    }
}
