using System;
using System.Collections.Generic;
using Core.Makeup.Data;
using Core.Makeup.Enums;
using Core.Makeup.Models;
using Core.Makeup.Views;
using UnityEngine;
using Zenject;

namespace Core.Makeup.StateMachine
{
    public class MakeupBookController : IInitializable, IDisposable
    {
        private readonly MakeupBookView _bookView;
        private readonly List<MakeupTabConfig> _tabConfigs;
        private readonly MakeupRuntimeContext _context;

        private int _selectedTabIndex;

        public event Action<MakeupToolType, Sprite> ToolPrepared = delegate { };

        public MakeupBookController(MakeupBookView bookView, List<MakeupTabConfig> tabConfigs, MakeupRuntimeContext context)
        {
            _bookView = bookView;
            _tabConfigs = tabConfigs;
            _context = context;
        }

        public void Initialize()
        {
            SubscribeEvents();
            SetupTabs();
            SelectTab(0);
            SelectColor(0);
        }

        public void Dispose() => UnsubscribeEvents();

        private void SubscribeEvents()
        {
            for (int index = 0; index < _bookView.TabButtons.Count; index++)
            {
                _bookView.TabButtons[index].Clicked += OnTabClicked;
            }

            for (int index = 0; index < _bookView.ColorItems.Count; index++)
            {
                _bookView.ColorItems[index].Clicked += OnColorClicked;
            }
        }

        private void UnsubscribeEvents()
        {
            for (int index = 0; index < _bookView.TabButtons.Count; index++)
            {
                _bookView.TabButtons[index].Clicked -= OnTabClicked;
            }

            for (int index = 0; index < _bookView.ColorItems.Count; index++)
            {
                _bookView.ColorItems[index].Clicked -= OnColorClicked;
            }
        }

        private void SetupTabs()
        {
            for (int index = 0; index < _bookView.TabButtons.Count; index++)
            {
                MakeupTabConfig tabConfig = _tabConfigs[index];
                _bookView.TabButtons[index].Configure(index, tabConfig.DefaultTabSprite, tabConfig.SelectedTabSprite, tabConfig.SelectedYOffset);
            }
        }

        private void OnTabClicked(int tabIndex)
        {
            SelectTab(tabIndex);
            SelectColor(0);
        }

        private void OnColorClicked(int colorIndex)
        {
            SelectColor(colorIndex);
            ToolPrepared.Invoke(_tabConfigs[_selectedTabIndex].ToolType, _context.CurrentHeldToolSprite);
        }

        private void SelectTab(int tabIndex)
        {
            _selectedTabIndex = tabIndex;

            for (int index = 0; index < _bookView.TabButtons.Count; index++)
            {
                MakeupTabConfig tabConfig = _tabConfigs[index];
                _bookView.TabButtons[index].SetVisual(index == tabIndex, tabConfig.DefaultTabSprite, tabConfig.SelectedTabSprite);
            }

            List<MakeupColorOption> colors = _tabConfigs[_selectedTabIndex].Colors;
            for (int index = 0; index < _bookView.ColorItems.Count; index++)
            {
                if (index < colors.Count)
                {
                    _bookView.ColorItems[index].Configure(index, colors[index].ColorSprite);
                    continue;
                }

                _bookView.ColorItems[index].Hide();
            }
        }

        private void SelectColor(int colorIndex)
        {
            MakeupTabConfig tabConfig = _tabConfigs[_selectedTabIndex];
            MakeupColorOption selectedColor = tabConfig.Colors[colorIndex];
            Sprite rightToolSprite = selectedColor.UseToolSprite ? selectedColor.ToolSprite : tabConfig.ToolBaseSprite;

            _context.CurrentTool = tabConfig.ToolType;
            _context.CurrentHeldToolSprite = rightToolSprite;
            _bookView.SetRightToolVisual(tabConfig.ToolType, rightToolSprite);

            switch (tabConfig.ToolType)
            {
                case MakeupToolType.Blush:
                    _context.CurrentBlushEffect = selectedColor.AppliedEffect;
                    break;
                case MakeupToolType.Eyeshadow:
                    _context.CurrentEyeshadowEffect = selectedColor.AppliedEffect;
                    break;
                case MakeupToolType.Lipstick:
                    _context.CurrentLipstickEffect = selectedColor.AppliedEffect;
                    break;
            }
        }
    }
}
