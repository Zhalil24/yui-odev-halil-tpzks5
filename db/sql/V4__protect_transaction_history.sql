-- Transaction history is append-only: rows can never be deleted or truncated.
CREATE FUNCTION prevent_transaction_delete() RETURNS trigger
LANGUAGE plpgsql AS $$
BEGIN
    RAISE EXCEPTION 'Transaction history is immutable: % is not allowed on transactions', TG_OP;
END;
$$;

CREATE TRIGGER trg_transactions_prevent_delete
    BEFORE DELETE ON transactions
    FOR EACH ROW EXECUTE FUNCTION prevent_transaction_delete();

CREATE TRIGGER trg_transactions_prevent_truncate
    BEFORE TRUNCATE ON transactions
    FOR EACH STATEMENT EXECUTE FUNCTION prevent_transaction_delete();

-- Only a pending transaction may change, and only its status related columns.
CREATE FUNCTION protect_transaction_update() RETURNS trigger
LANGUAGE plpgsql AS $$
BEGIN
    IF OLD.status <> 1 THEN
        RAISE EXCEPTION 'Transaction % is finalized and cannot be modified', OLD.transaction_no;
    END IF;

    IF NEW.transaction_no    <> OLD.transaction_no
       OR NEW.type           <> OLD.type
       OR NEW.amount         <> OLD.amount
       OR NEW.created_at     <> OLD.created_at
       OR NEW.source_account_id IS DISTINCT FROM OLD.source_account_id
       OR NEW.target_account_id IS DISTINCT FROM OLD.target_account_id THEN
        RAISE EXCEPTION 'Only status, failure_reason and completed_at of transaction % can change', OLD.transaction_no;
    END IF;

    RETURN NEW;
END;
$$;

CREATE TRIGGER trg_transactions_protect_update
    BEFORE UPDATE ON transactions
    FOR EACH ROW EXECUTE FUNCTION protect_transaction_update();
