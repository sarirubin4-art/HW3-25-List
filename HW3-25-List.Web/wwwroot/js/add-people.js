$(() => {
	$("#add-rows").on("click", function () {
		let data = parseInt($("#add-rows").attr('data'));
		addRow(data+1);
	})

	$("#delete-row").on("click", function () {
		let rows = parseInt($("#add-rows").attr('data'));
		if (rows > 0){
			$("#ppl-rows").html("");
			for (let i = 0; i < rows; i++) {
				addRow(i);
			}
		}
	});

});
function addRow(rowNum) {
	$("#ppl-rows").append(`
		<div class="row person-row" style="margin-bottom: 10px;">
				<div class="col-md-4">
				<input class="form-control" type="text" name="people[${rowNum}].firstname" placeholder="First Name" />
					</div>
					<div class="col-md-4">
						<input class="form-control" type="text" name="people[${rowNum}].lastname" placeholder="Last Name" />
					</div>
					<div class="col-md-4">
						<input class="form-control" type="text" name="people[${rowNum}].age" placeholder="Age" />
					</div>
				</div > `);
	$("#add-rows").attr('data', rowNum);
};