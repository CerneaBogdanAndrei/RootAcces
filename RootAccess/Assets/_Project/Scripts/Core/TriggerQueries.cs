using System.Collections.Generic;
using UnityEngine;

namespace RootAccess.Core
{
    /// <summary>
    /// Physics2D queries that must see trigger colliders (terminals, network nodes, elevator zones are triggers).
    /// The project turns <see cref="Physics2D.queriesHitTriggers"/> off so ground probes and vision raycasts ignore
    /// trigger volumes, and in Unity 6.3 that flag also hides triggers from overlap queries whose
    /// <see cref="ContactFilter2D.useTriggers"/> is true. These helpers raise the flag for one query and restore it.
    /// </summary>
    public static class TriggerQueries
    {
        /// <summary><see cref="Physics2D.OverlapCircle(Vector2, float, ContactFilter2D, List{Collider2D})"/> including trigger colliders.</summary>
        public static int OverlapCircle(Vector2 center, float radius, ContactFilter2D filter, List<Collider2D> results)
        {
            bool previous = Physics2D.queriesHitTriggers;
            Physics2D.queriesHitTriggers = true;
            try
            {
                filter.useTriggers = true;
                return Physics2D.OverlapCircle(center, radius, filter, results);
            }
            finally
            {
                Physics2D.queriesHitTriggers = previous;
            }
        }
    }
}
