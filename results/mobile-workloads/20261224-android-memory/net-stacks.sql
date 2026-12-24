-- Run locally with Perfetto trace_processor_shell on a single benchmark PID.
-- Keep this output private. It can include app paths and absolute clock readings.
-- Bytes are per callsite. Never add repeated rows for different frames of a stack.
WITH RECURSIVE
net AS (
  SELECT upid, callsite_id, SUM(size) AS net_bytes, SUM(count) AS net_count,
         MIN(ts) AS first_dump_ns, MAX(ts) AS last_dump_ns
  FROM heap_profile_allocation
  WHERE heap_name = 'libc.malloc'
  GROUP BY upid, callsite_id
  HAVING SUM(size) != 0
),
frames(site, frame_id, caller, depth) AS (
  SELECT id, frame_id, parent_id, 0 FROM stack_profile_callsite
  WHERE id IN (SELECT callsite_id FROM net)
  UNION ALL
  SELECT x.site, c.frame_id, c.parent_id, x.depth + 1
  FROM frames x JOIN stack_profile_callsite c ON x.caller = c.id
)
SELECT n.upid, n.callsite_id, n.net_bytes, n.net_count, n.first_dump_ns, n.last_dump_ns,
       x.depth, m.build_id, m.name AS image, f.rel_pc, f.name AS symbol
FROM net n
LEFT JOIN frames x ON n.callsite_id = x.site
LEFT JOIN stack_profile_frame f ON f.id = x.frame_id
LEFT JOIN stack_profile_mapping m ON m.id = f.mapping
ORDER BY n.net_bytes DESC, n.callsite_id, x.depth;
