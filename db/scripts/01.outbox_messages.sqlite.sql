
CREATE TABLE IF NOT EXISTS outbox_message_status_types (
    id            INTEGER PRIMARY KEY,
    name          TEXT NOT NULL,
    -- audit
    created_by    TEXT,
    created_on    TEXT,
    updated_by    TEXT,
    updated_on    TEXT,
    change_source TEXT,
    active        integer not null
);

insert into outbox_message_status_types(id, name, change_source, active) values
(0, 'Pending', 'init create', 1),
(10, 'Processing', 'init create', 1),
(20, 'Processed', 'init create', 1),
(30, 'Failed', 'init create', 1);

CREATE TABLE IF NOT EXISTS outbox_messages (
    id              INTEGER PRIMARY KEY AUTOINCREMENT,
    entity_id       TEXT    NULL,
    event_type_name TEXT    NOT NULL,
    payload         TEXT    NOT NULL,
    occurred_on     TEXT    NOT NULL,
    status_id       INTEGER NOT NULL DEFAULT 0,
    attempts        INTEGER NOT NULL DEFAULT 0,
    next_attempt_on TEXT    NULL,
    lock_token      TEXT    NULL,
    locked_until    TEXT    NULL,
    last_error      TEXT    NULL,
    correlation_id  TEXT    NULL,
    -- audit
    created_by      TEXT    NULL,
    created_on      TEXT    NOT NULL DEFAULT (strftime('%Y-%m-%d %H:%M:%f', 'now')),
    updated_by      TEXT    NULL,
    updated_on      TEXT    NULL,
    change_source   TEXT    NULL,
    active          integer not null,
    CONSTRAINT fk_outbox_messages_status_id
        FOREIGN KEY (status_id) REFERENCES outbox_message_status_types (id)
);

CREATE INDEX IF NOT EXISTS ix_outbox_messages
    ON outbox_messages (id, next_attempt_on, locked_until, attempts, status_id, active);

CREATE INDEX IF NOT EXISTS ix_outbox_processed
    ON outbox_messages (id, status_id, active, updated_on);
