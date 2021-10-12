var arrEntityField;
var cBtn = document.getElementById('checkBtn');
var cancelBtn = document.getElementById('cancelBtn');
$(document).ready(function () {
    var className = $("#ClassName").val();
    className = className.replace(/\'/g, "");
    $.ajax({
        url: "/UserClassField/GetListWithPager?ClassName=" + className + "&page=1&rows=100",
        dataType: "json",
        async: false,
        type: "get",
        success: function (res) {
            if (res.rows.length > 0) {
                arrEntityField = new Array(res.rows.length);
                for (var i = 0; i <= res.rows.length - 1; i++) {
                    arrEntityField.push(res.rows[i].entityField);
                }
            }
        },
    });

    $.ajax({
        url: "/ClassField/GetListWithPager?ClassName=" + className + "&page=1&rows=100&sidx=Id&sord=asc",
        dataType: "json",
        async: true,
        type: "get",
        success: function (req) {
            if (req.rows.length > 0) {
                for (var i = 0; i <= req.rows.length - 1; i++) {
                    if (common.isEmpty(arrEntityField) || isInArray(arrEntityField, req.rows[i].entityField)) {
                        $("#checkbox_list").append(
                            "<label>"
                            + "<input name='ClassField' type='checkbox' checked='checked' onclick=\"checkedThis(this);\" value="
                            + req.rows[i].entityField
                            + " title=" + req.rows[i].entityFieldDescribe + ">"
                            + req.rows[i].entityFieldDescribe
                            + "</label>" + "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;"
                        );
                    } else {
                        $("#checkbox_list").append(
                            "<label>"
                            + "<input name='ClassField' type='checkbox' onclick=\"checkedThis(this);\" value="
                            + req.rows[i].entityField
                            + " title=" + req.rows[i].entityFieldDescribe + ">"
                            + req.rows[i].entityFieldDescribe
                            + "</label>" + "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;"
                        );
                    }

                    if ((i + 1) % 8 == 0) {
                        $("#checkbox_list").append("<br>");
                    }
                }
            }
        },
    });
});

//使用循环的方式判断一个元素是否存在于一个数组中
//param {Object} arr 数组
//param {Object} value 元素值
function isInArray(arr, value) {
    if (arr == null)
        return false;
    for (var i = 0; i < arr.length; i++) {
        if (value === arr[i]) {
            return true;
        }
    }
    return false;
}

//可选多个或是不选
function checkedThis(obj) {
    if (obj.checked) {
        obj.checked = true;
    } else {
        obj.checked = false;
    }
}

cBtn.onclick = function () {
    var classField = document.getElementsByName('ClassField');
    for (var i = 0; i < classField.length; i++) {
        classField[i].checked = true;
    }
}

cancelBtn.onclick = function () {
    var classField = document.getElementsByName('ClassField');
    for (var i = 0; i < classField.length; i++) {
        classField[i].checked = false;
    }
}

$("#btnSave").click(function () {
    var className = $("#ClassName").val();
    className = className.replace(/\'/g, "");
    var entityFields = "";
    var entityFieldDescribes = "";
    $('input:checkbox[name=ClassField]:checked').each(function (i) {
        if (i == 0) {
            entityFields = $(this).val();
            entityFieldDescribes = this.title;
        }
        else {
            entityFields += "," + $(this).val();
            entityFieldDescribes += "," + this.title;
        }
    });

    $.ajax({
        url: "/UserClassField/EditUserField?className=" + className + "&entityFields=" + entityFields + "&entityFieldDescribes=" + entityFieldDescribes,
        dataType: "json",
        async: true,
        type: "post",
        success: function (req) {
            if (req && req.flag) {
                $('#loading').show();
                $("#btnSave").button("loading");
                var index = parent.layer.getFrameIndex(window.name);
                parent.layer.close(index);
            } else {
                alert("操作失败：" + res.msg);
            }
        },
    });
});

$("#btnBack").bind("click", function (e) {
    var index = parent.layer.getFrameIndex(window.name);
    parent.layer.close(index);
});