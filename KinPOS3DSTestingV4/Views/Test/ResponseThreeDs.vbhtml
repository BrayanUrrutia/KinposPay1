@Code
    ViewData("Title") = "ResponseThreeDs"
    Dim jss = New System.Web.Script.Serialization.JavaScriptSerializer()
    Dim ReqModirum = jss.Serialize(ViewBag.ResAuth)

End Code
<h2>ResponseThreeDs</h2>


<script src="https://code.jquery.com/jquery-3.6.0.min.js"></script>
<script type="text/javascript">
      $(document).ready(function () {

          let DataResponse = `@Html.Raw(ReqModirum)`;
          //console.log(DataResponse)
          window.parent.postMessage(DataResponse, window.location.origin);

      });
</script>