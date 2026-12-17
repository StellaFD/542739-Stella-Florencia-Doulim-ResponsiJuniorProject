--READ proyek: untuk dropdown dan grid proyek
CREATE OR REPLACE FUNCTION st_select_proyek()
RETURNS TABLE(
	id_proyek int, nama_proyek varchar, client varchar, budget numeric
)LANGUAGE sql AS $$
	SELECT p.id_proyek, p.nama_proyek, p.client, p.budget
	FROM proyek p
	order by p.id_proyek;
$$;

--READ DEVELOPER
CREATE OR REPLACE FUNCTION st_select()
RETURNS table(id_dev int, nama_dev varchar, id_proyek int, nama_proyek varchar, 
status_kontrak varchar, fitur_selesai int, jumlah_bug int)
language sql as $$
select d.id_dev, d.nama_dev, d.id_proyek, p.nama_proyek,
d.status_kontrak, d.fitur_selesai, d.jumlah_bug
from developer d
join proyek p ON p.id_proyek = d.id_proyek
order by d.id_dev;
$$;

--INSERT
create or replace function st_insert(
p_nama text, p_proyek int, p_kontrak text, p_fitur int, p_bug int
)returns int language plpgsql as $$
begin
	insert into developer
	(nama_dev, id_proyek, status_kontrak, fitur_selesai, jumlah_bug)
	values (p_nama, p_proyek, p_kontrak, p_fitur, p_bug);
	return case when found then 1 else 0 end;
END;
$$;

--UPDATE
create or replace function st_update(
p_id int, p_nama text, p_proyek int, p_kontrak text, p_fitur int, p_bug int
)returns int language plpgsql as $$
begin
	update developer
	set nama_dev = p_nama, id_proyek = p_proyek,
	status_kontrak = p_kontrak, fitur_selesai = p_fitur, jumlah_bug = p_bug
	where id_dev = p_id;
	return case when found then 1 else 0 end;
END;
$$;

--DELETE
create or replace function st_delete(p_id int)
returns int language plpgsql as $$
begin
	delete from developer where id_dev = p_id;
	return case when found then 1 else 0 end;
END;
$$;