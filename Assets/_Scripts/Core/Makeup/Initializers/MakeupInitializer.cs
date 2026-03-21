using Core.Makeup.Models;
using Core.Makeup.Views;
using Zenject;

namespace Core.Makeup.Initializers
{
    public class MakeupInitializer : IInitializable
    {
        private readonly MakeupRuntimeContext _context;
        private readonly CharacterFaceView _characterFaceView;

        public MakeupInitializer(MakeupRuntimeContext context, CharacterFaceView characterFaceView)
        {
            _context = context;
            _characterFaceView = characterFaceView;
        }

        public void Initialize()
        {
            _context.Reset();
            _characterFaceView.SetInitialFace();
        }
    }
}
