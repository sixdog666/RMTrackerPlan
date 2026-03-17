using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace RMTrackerPlan.Behaviors
{
    public static class TreeViewSelectedItemBehavior
    {
        public static readonly DependencyProperty SelectedItemProperty =
            DependencyProperty.RegisterAttached(
                "SelectedItem",
                typeof(object),
                typeof(TreeViewSelectedItemBehavior),
                new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnSelectedItemChanged));

        public static object GetSelectedItem(DependencyObject obj)
            => obj.GetValue(SelectedItemProperty);

        public static void SetSelectedItem(DependencyObject obj, object value)
            => obj.SetValue(SelectedItemProperty, value);

        private static void OnSelectedItemChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is TreeView treeView)
            {
                treeView.SelectedItemChanged -= TreeView_SelectedItemChanged;
                treeView.SelectedItemChanged += TreeView_SelectedItemChanged;

                // 初始同步
                if (e.NewValue != null)
                {
                    SelectItem(treeView, e.NewValue);
                }
            }
        }

        private static void TreeView_SelectedItemChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
        {
            if (sender is TreeView treeView)
            {
                SetSelectedItem(treeView, e.NewValue);
            }
        }

        // 递归查找并选中对应项
        private static bool SelectItem(ItemsControl parent, object itemToSelect)
        {
            if (parent == null) return false;

            foreach (var item in parent.Items)
            {
                // try get container for this item
                var container = parent.ItemContainerGenerator.ContainerFromItem(item) as ItemsControl;

                if (item == itemToSelect)
                {
                    // found the item, select its container
                    var tvi = container as TreeViewItem;
                    if (tvi != null)
                    {
                        // ensure ancestors are expanded
                        ExpandAncestors(tvi);
                        tvi.IsSelected = true;
                        tvi.BringIntoView();
                        tvi.Focus();
                        return true;
                    }

                    // if parent is TreeView and container is null, try to expand top-level
                    if (parent is TreeView tv)
                    {
                        // nothing more we can do for now
                        return false;
                    }
                }

                // descend into children
                if (container != null)
                {
                    // If the container is a TreeViewItem, make sure it's generated (expanded)
                    if (container is TreeViewItem childTvi)
                    {
                        // ensure child items are generated so recursion can find deeper containers
                        if (!childTvi.IsExpanded)
                        {
                            childTvi.IsExpanded = true;
                            // force item containers to generate
                            childTvi.UpdateLayout();
                        }
                    }

                    if (SelectItem(container, itemToSelect))
                    {
                        // if found in descendant, ensure this container is expanded
                        if (container is TreeViewItem parentTvi)
                        {
                            parentTvi.IsExpanded = true;
                        }
                        return true;
                    }
                }
            }

            return false;
        }

        private static void ExpandAncestors(TreeViewItem item)
        {
            var parent = ItemsControl.ItemsControlFromItemContainer(item) as TreeViewItem;
            if (parent != null)
            {
                if (!parent.IsExpanded)
                    parent.IsExpanded = true;
                ExpandAncestors(parent);
            }
        }
    }
}
